using Microsoft.EntityFrameworkCore;
using Plannify.Application.Contracts;
using Plannify.Data;
using Plannify.Domain.Entities;

namespace Plannify.Services;

/// <summary>
/// Timetable generator — Greedy CSP with deferred teacher/room assignment.
///
/// KEY FIXES over v1
/// =================
/// FIX 1 — Deferred teacher assignment
///   Teachers are NOT assigned at data-load time.  The algorithm finds the
///   least-loaded available teacher at the moment each slot is placed.
///   This prevents the round-robin bug where MCA 'A' and MCA 'B' both got
///   the same teacher for the same subject, making both impossible to schedule
///   at the same time.
///
/// FIX 2 — Day-spread window ordering
///   Windows are re-ordered so the algorithm offers Mon/Tue/Wed/Thu/Fri before
///   offering Mon a second time.  A subject needing 3 slots now gets Mon+Wed+Fri
///   instead of Mon+Mon+Mon, which distributes load and reduces conflicts.
///
/// FIX 3 — Deferred room assignment
///   Rooms are NOT pre-assigned.  At slot time the algorithm picks the smallest
///   adequate available room.  If the preferred room is busy it automatically
///   falls back to any other free room.
///
/// FIX 4 — Soft-penalty baseline
///   S4 is now relative to StartHour, so a 9 AM slot scores 0 instead of 4.5,
///   eliminating the artificial penalty that was inflating soft-violation counts.
/// </summary>
public class SchedulingService : ISchedulingService
{
    private readonly AppDbContext _db;
    public SchedulingService(AppDbContext db) => _db = db;

    // ──────────────────────────────────────────────────────────
    //  Public API
    // ──────────────────────────────────────────────────────────

    public async Task<SchedulingResult> GenerateTimetableAsync(SchedulingRequest req)
    {
        var result = new SchedulingResult();

        var data = await LoadSchedulingDataAsync(req);

        if (!data.Assignments.Any())
        {
            result.Success = false;
            result.Messages.Add("No subject assignments found for the given scope. " +
                                "Make sure subjects are assigned to teachers and classes.");
            return result;
        }

        if (req.ClearExisting)
            await ClearExistingSlotsAsync(req);

        // Occupied set starts from already-persisted slots
        var committed = await LoadCommittedSlotsAsync(req);

        // Build windows in day-spread order (Mon9, Tue9, Wed9... Mon10, Tue10...)
        var windows = BuildDaySpreadWindows(req);

        // Sort: most constrained assignments first
        var ordered = OrderByDifficulty(data.Assignments, data);

        var newSlots = new List<TimetableSlot>();

        foreach (var asgn in ordered)
        {
            int slotsNeeded  = asgn.WeeklySlotsRequired;
            int scheduled    = 0;
            int? lockedTeacher = null; // once first slot placed, teacher is locked

            // Track which days we've already scheduled this assignment on
            // to avoid scheduling the same subject twice on the same day
            var usedDays = new HashSet<DayOfWeek>();

            foreach (var window in windows)
            {
                if (scheduled >= slotsNeeded) break;

                // Prefer different days for each slot of this assignment
                if (usedDays.Contains(window.Day) && usedDays.Count < req.WorkingDays.Length)
                    continue;

                // Determine which teacher to try
                int teacherToUse = lockedTeacher ?? 0;

                // Find an available teacher if not yet locked
                if (teacherToUse == 0)
                {
                    teacherToUse = FindAvailableTeacher(asgn, window, committed, newSlots, req, data);
                    if (teacherToUse == 0) continue; // no teacher free at this time
                }
                else
                {
                    // Verify the locked teacher is still free at this window
                    if (!IsTeacherFree(teacherToUse, window, committed, newSlots, req))
                        continue;
                }

                // Find an available room
                int roomToUse = FindAvailableRoom(asgn.ClassSize, window, committed, newSlots, data);
                if (roomToUse == 0) continue; // no room free

                // Check class is free
                if (!IsClassFree(asgn.ClassId, window, committed, newSlots)) continue;

                // Check daily load limits
                if (!PassesDailyLimits(teacherToUse, window, newSlots, req)) continue;

                // Lock teacher after first successful slot
                lockedTeacher = teacherToUse;

                var slot = BuildSlot(asgn, teacherToUse, roomToUse, window, req);
                newSlots.Add(slot);

                committed.Add(new CommittedSlot
                {
                    TeacherId = teacherToUse,
                    RoomId    = roomToUse,
                    ClassId   = asgn.ClassId,
                    Day       = window.Day,
                    StartTime = window.Start,
                    EndTime   = window.End
                });

                usedDays.Add(window.Day);
                scheduled++;

                // Soft penalty reporting
                double penalty = ComputeSoftPenalty(asgn, teacherToUse, roomToUse, window, newSlots, data, req);
                if (penalty > 5)
                    RecordSoftViolation(asgn, penalty, result, data);
            }

            // Update class summary
            EnsureClassSummary(result, asgn, data);
            var summary = result.ClassSummaries.First(s => s.ClassId == asgn.ClassId);
            summary.AssignmentsTotal++;

            if (scheduled >= slotsNeeded)
            {
                summary.AssignmentsScheduled++;
            }
            else
            {
                int missing = slotsNeeded - scheduled;
                summary.AssignmentsFailed += missing;
                result.ConflictsDetected  += missing;
                result.Violations.Add(new SchedulingViolation
                {
                    Type        = "HardConstraint",
                    Description = $"Could not schedule {missing} slot(s) for " +
                                  $"{data.SubjectNames.GetValueOrDefault(asgn.SubjectId, $"Subject {asgn.SubjectId}")} " +
                                  $"in {data.Classes.GetValueOrDefault(asgn.ClassId)?.BatchName ?? $"Class {asgn.ClassId}"}",
                    Details     = "No conflict-free time window was available. " +
                                  "Consider adding teachers/rooms, adjusting hours, or reducing weekly load."
                });
            }
        }

        if (newSlots.Count > 0)
        {
            await _db.TimetableSlots.AddRangeAsync(newSlots);
            await _db.SaveChangesAsync();
        }

        result.SlotsGenerated = newSlots.Count;
        result.Success        = result.ConflictsDetected == 0;
        result.Messages.Add(result.Success
            ? $"Generation complete – {result.SlotsGenerated} slot(s) created with no hard conflicts."
            : $"Generation finished with {result.ConflictsDetected} unresolvable conflict(s). " +
              $"Partial timetable of {result.SlotsGenerated} slot(s) was saved.");

        return result;
    }

    public async Task<SchedulingResult> ValidateTimetableAsync(int semesterId)
    {
        var result = new SchedulingResult();
        var slots  = await _db.TimetableSlots.Where(s => s.SemesterId == semesterId).ToListAsync();

        var teacherConflicts = slots
            .Where(s => s.TeacherId.HasValue)
            .GroupBy(s => (s.TeacherId!.Value, s.Day, s.StartTime))
            .Where(g => g.Count() > 1);

        foreach (var g in teacherConflicts)
        {
            result.Violations.Add(new SchedulingViolation
            {
                Type        = "HardConstraint",
                Description = $"Teacher {g.Key.Value} double-booked on {g.Key.Day} at {g.Key.StartTime:HH\\:mm}",
                Details     = $"Slot IDs: {string.Join(", ", g.Select(s => s.Id))}"
            });
            result.ConflictsDetected++;
        }

        var roomConflicts = slots
            .Where(s => s.RoomId.HasValue)
            .GroupBy(s => (s.RoomId!.Value, s.Day, s.StartTime))
            .Where(g => g.Count() > 1);

        foreach (var g in roomConflicts)
        {
            result.Violations.Add(new SchedulingViolation
            {
                Type        = "HardConstraint",
                Description = $"Room {g.Key.Value} double-booked on {g.Key.Day} at {g.Key.StartTime:HH\\:mm}",
                Details     = $"Slot IDs: {string.Join(", ", g.Select(s => s.Id))}"
            });
            result.ConflictsDetected++;
        }

        var classConflicts = slots
            .GroupBy(s => (s.ClassBatchId, s.Day, s.StartTime))
            .Where(g => g.Count() > 1);

        foreach (var g in classConflicts)
        {
            result.Violations.Add(new SchedulingViolation
            {
                Type        = "HardConstraint",
                Description = $"Class {g.Key.ClassBatchId} has overlap on {g.Key.Day} at {g.Key.StartTime:HH\\:mm}",
                Details     = $"Slot IDs: {string.Join(", ", g.Select(s => s.Id))}"
            });
            result.ConflictsDetected++;
        }

        result.Success = result.ConflictsDetected == 0;
        result.Messages.Add(result.Success ? "No hard conflicts found." :
            $"{result.ConflictsDetected} hard constraint violation(s) detected.");
        return result;
    }

    // ──────────────────────────────────────────────────────────
    //  Data loading
    // ──────────────────────────────────────────────────────────

    private async Task<SchedulingData> LoadSchedulingDataAsync(SchedulingRequest req)
    {
        int? targetSemNumber = null;
        if (req.SemesterId.HasValue)
        {
            var sem = await _db.Semesters.FindAsync(req.SemesterId.Value);
            if (sem != null) targetSemNumber = sem.SemesterNumber;
        }

        var classQuery = _db.ClassBatches
            .Where(c => c.AcademicYearId == req.AcademicYearId && c.IsActive);
        if (targetSemNumber.HasValue)
            classQuery = classQuery.Where(c => c.Semester == targetSemNumber.Value);
        if (req.ClassId.HasValue)
            classQuery = classQuery.Where(c => c.Id == req.ClassId.Value);

        var classes = await classQuery.ToDictionaryAsync(c => c.Id, c => c);

        if (!classes.Any())
            return new SchedulingData { Assignments = [], Rooms = [], Classes = classes,
                SubjectNames = [], TeacherNames = [],
                SemesterId = req.SemesterId ?? 0, AcademicYearId = req.AcademicYearId };

        var semNumbers  = classes.Values.Select(c => c.Semester).Distinct().ToList();
        var deptIds     = classes.Values.Select(c => c.DepartmentId).Distinct().ToList();

        var subjects = await _db.Subjects
            .Where(s => semNumbers.Contains(s.SemesterNumber) && deptIds.Contains(s.DepartmentId))
            .ToListAsync();

        // Load teachers grouped by department — used at slot-time, not pre-assigned
        var teachers = await _db.Teachers
            .Where(t => t.IsActive && deptIds.Contains(t.DepartmentId))
            .ToListAsync();

        var teachersByDept = teachers
            .GroupBy(t => t.DepartmentId)
            .ToDictionary(g => g.Key, g => g.Select(t => t.Id).ToList());

        var rooms = await _db.Rooms
            .Where(r => r.IsActive)
            .Select(r => new RoomInfo { RoomId = r.Id, Name = r.RoomNumber, Capacity = r.Capacity })
            .ToListAsync();

        // Build assignments — NO teacher or room pre-assigned here
        var assignments = new List<AssignmentInfo>();
        foreach (var cls in classes.Values)
        {
            var classSubjects = subjects
                .Where(s => s.SemesterNumber == cls.Semester && s.DepartmentId == cls.DepartmentId)
                .ToList();

            foreach (var subject in classSubjects)
            {
                assignments.Add(new AssignmentInfo
                {
                    AssignmentId        = assignments.Count + 1,
                    SubjectId           = subject.Id,
                    ClassId             = cls.Id,
                    ClassSize           = cls.Strength,
                    DepartmentId        = cls.DepartmentId,
                    WeeklySlotsRequired = subject.MaxClassesPerWeek > 0
                        ? subject.MaxClassesPerWeek
                        : Math.Max(subject.Credits, 1)
                });
            }
        }

        var subjectNames = await _db.Subjects.ToDictionaryAsync(s => s.Id, s => s.Name);
        var teacherNames = await _db.Teachers.ToDictionaryAsync(t => t.Id, t => t.FullName);

        return new SchedulingData
        {
            Assignments    = assignments,
            Rooms          = rooms,
            Classes        = classes,
            TeachersByDept = teachersByDept,
            SubjectNames   = subjectNames,
            TeacherNames   = teacherNames,
            SemesterId     = req.SemesterId ?? 0,
            AcademicYearId = req.AcademicYearId
        };
    }

    private async Task ClearExistingSlotsAsync(SchedulingRequest req)
    {
        IQueryable<TimetableSlot> toDelete;

        if (req.SemesterId.HasValue)
            toDelete = _db.TimetableSlots.Where(s => s.SemesterId == req.SemesterId.Value);
        else
        {
            var semIds = await _db.Semesters
                .Where(s => s.AcademicYearId == req.AcademicYearId)
                .Select(s => s.Id).ToListAsync();
            toDelete = _db.TimetableSlots.Where(s => semIds.Contains(s.SemesterId));
        }

        if (req.ClassId.HasValue)
            toDelete = toDelete.Where(s => s.ClassBatchId == req.ClassId.Value);

        _db.TimetableSlots.RemoveRange(toDelete);
        await _db.SaveChangesAsync();
    }

    private async Task<List<CommittedSlot>> LoadCommittedSlotsAsync(SchedulingRequest req)
    {
        IQueryable<TimetableSlot> query;

        if (req.SemesterId.HasValue)
            query = _db.TimetableSlots.Where(s => s.SemesterId == req.SemesterId.Value);
        else
        {
            var semIds = await _db.Semesters
                .Where(s => s.AcademicYearId == req.AcademicYearId)
                .Select(s => s.Id).ToListAsync();
            query = _db.TimetableSlots.Where(s => semIds.Contains(s.SemesterId));
        }

        var raw = await query.ToListAsync();
        return raw.Select(s => new CommittedSlot
        {
            TeacherId = s.TeacherId ?? 0,
            RoomId    = s.RoomId    ?? 0,
            ClassId   = s.ClassBatchId,
            Day       = Enum.Parse<DayOfWeek>(s.Day),
            StartTime = s.StartTime.ToTimeSpan(),
            EndTime   = s.EndTime.ToTimeSpan()
        }).ToList();
    }

    // ──────────────────────────────────────────────────────────
    //  Window enumeration — day-spread order
    // ──────────────────────────────────────────────────────────

    /// <summary>
    /// Returns windows in round-robin day order:
    ///   Mon 9:00, Tue 9:00, Wed 9:00, Thu 9:00, Fri 9:00,
    ///   Mon 10:00, Tue 10:00, ...
    ///
    /// This ensures that when a subject needs 3 slots, the greedy loop picks
    /// Monday + Tuesday + Wednesday rather than Monday × 3.
    /// </summary>
    private static List<TimeWindow> BuildDaySpreadWindows(SchedulingRequest req)
    {
        var slotSpan = TimeSpan.FromMinutes(req.SlotDurationMinutes);
        var endTime  = TimeSpan.FromHours(req.EndHour);

        // Build time ticks
        var ticks = new List<TimeSpan>();
        for (var t = TimeSpan.FromHours(req.StartHour); t + slotSpan <= endTime; t += slotSpan)
            ticks.Add(t);

        // Emit day-by-day for each time tick
        var windows = new List<TimeWindow>();
        foreach (var tick in ticks)
            foreach (var day in req.WorkingDays)
                windows.Add(new TimeWindow(day, tick, tick + slotSpan));

        return windows;
    }

    // ──────────────────────────────────────────────────────────
    //  Assignment ordering — most constrained first
    // ──────────────────────────────────────────────────────────

    private static List<AssignmentInfo> OrderByDifficulty(
        List<AssignmentInfo> assignments, SchedulingData data)
    {
        return assignments
            .OrderByDescending(a => a.WeeklySlotsRequired)  // most slots needed first
            .ThenByDescending(a =>                          // busiest departments first
                assignments.Count(x => x.DepartmentId == a.DepartmentId))
            .ThenBy(a => a.ClassId)                         // consistent tie-break
            .ToList();
    }

    // ──────────────────────────────────────────────────────────
    //  FIX 1 — Deferred teacher finder
    // ──────────────────────────────────────────────────────────

    /// <summary>
    /// Finds the least-loaded available teacher in the assignment's department
    /// who is free at the given window.
    /// Returns 0 if no teacher is available.
    /// </summary>
    private static int FindAvailableTeacher(
        AssignmentInfo      asgn,
        TimeWindow          win,
        List<CommittedSlot> committed,
        List<TimetableSlot> newSlots,
        SchedulingRequest   req,
        SchedulingData      data)
    {
        if (!data.TeachersByDept.TryGetValue(asgn.DepartmentId, out var candidates) || candidates.Count == 0)
            return 0;

        var dayStr = win.Day.ToString();

        bool IsOverlap(TimeSpan s, TimeSpan e, TimeSpan cs, TimeSpan ce) => s < ce && e > cs;

        // Pick the teacher with the fewest total slots (most balanced load)
        var available = candidates
            .Where(tid =>
            {
                // Free in committed set?
                bool busyCommitted = committed.Any(c =>
                    c.TeacherId == tid && c.Day == win.Day &&
                    IsOverlap(win.Start, win.End, c.StartTime, c.EndTime));
                if (busyCommitted) return false;

                // Free in newSlots?
                bool busyNew = newSlots.Any(s =>
                    s.TeacherId == tid && s.Day == dayStr &&
                    IsOverlap(win.Start, win.End, s.StartTime.ToTimeSpan(), s.EndTime.ToTimeSpan()));
                if (busyNew) return false;

                // Daily load limit
                int slotsToday = newSlots.Count(s => s.TeacherId == tid && s.Day == dayStr);
                if (slotsToday >= req.MaxSlotsPerTeacherPerDay) return false;

                // Consecutive limit
                int consecutive = CountConsecutive(tid, win, newSlots, req);
                if (consecutive >= req.MaxConsecutiveSlotsPerTeacher) return false;

                return true;
            })
            .OrderBy(tid => newSlots.Count(s => s.TeacherId == tid)) // least loaded
            .FirstOrDefault();

        return available;
    }

    private static bool IsTeacherFree(
        int teacherId, TimeWindow win,
        List<CommittedSlot> committed, List<TimetableSlot> newSlots, SchedulingRequest req)
    {
        var dayStr = win.Day.ToString();
        bool IsOverlap(TimeSpan s, TimeSpan e, TimeSpan cs, TimeSpan ce) => s < ce && e > cs;

        if (committed.Any(c =>
            c.TeacherId == teacherId && c.Day == win.Day &&
            IsOverlap(win.Start, win.End, c.StartTime, c.EndTime))) return false;

        if (newSlots.Any(s =>
            s.TeacherId == teacherId && s.Day == dayStr &&
            IsOverlap(win.Start, win.End, s.StartTime.ToTimeSpan(), s.EndTime.ToTimeSpan()))) return false;

        int slotsToday = newSlots.Count(s => s.TeacherId == teacherId && s.Day == dayStr);
        if (slotsToday >= req.MaxSlotsPerTeacherPerDay) return false;

        if (CountConsecutive(teacherId, win, newSlots, req) >= req.MaxConsecutiveSlotsPerTeacher)
            return false;

        return true;
    }

    // ──────────────────────────────────────────────────────────
    //  FIX 3 — Deferred room finder
    // ──────────────────────────────────────────────────────────

    /// <summary>
    /// Finds the smallest available room that fits classSize students.
    /// Falls back to largest available room if none is large enough.
    /// Returns 0 if no room is free at this window.
    /// </summary>
    private static int FindAvailableRoom(
        int                 classSize,
        TimeWindow          win,
        List<CommittedSlot> committed,
        List<TimetableSlot> newSlots,
        SchedulingData      data)
    {
        var dayStr = win.Day.ToString();
        bool IsOverlap(TimeSpan s, TimeSpan e, TimeSpan cs, TimeSpan ce) => s < ce && e > cs;

        var freeRooms = data.Rooms.Where(r =>
        {
            bool busyCommitted = committed.Any(c =>
                c.RoomId == r.RoomId && c.Day == win.Day &&
                IsOverlap(win.Start, win.End, c.StartTime, c.EndTime));
            if (busyCommitted) return false;

            bool busyNew = newSlots.Any(s =>
                s.RoomId == r.RoomId && s.Day == dayStr &&
                IsOverlap(win.Start, win.End, s.StartTime.ToTimeSpan(), s.EndTime.ToTimeSpan()));
            return !busyNew;
        }).ToList();

        // Prefer adequate rooms first (capacity >= class size), then best available
        return freeRooms
            .Where(r => r.Capacity >= classSize)
            .OrderBy(r => r.Capacity)                  // smallest adequate
            .Select(r => (int?)r.RoomId)
            .FirstOrDefault()
            ?? freeRooms
               .OrderByDescending(r => r.Capacity)     // largest available fallback
               .Select(r => (int?)r.RoomId)
               .FirstOrDefault()
            ?? 0;
    }

    private static bool IsClassFree(
        int classId, TimeWindow win,
        List<CommittedSlot> committed, List<TimetableSlot> newSlots)
    {
        var dayStr = win.Day.ToString();
        bool IsOverlap(TimeSpan s, TimeSpan e, TimeSpan cs, TimeSpan ce) => s < ce && e > cs;

        if (committed.Any(c =>
            c.ClassId == classId && c.Day == win.Day &&
            IsOverlap(win.Start, win.End, c.StartTime, c.EndTime))) return false;

        if (newSlots.Any(s =>
            s.ClassBatchId == classId && s.Day == dayStr &&
            IsOverlap(win.Start, win.End, s.StartTime.ToTimeSpan(), s.EndTime.ToTimeSpan()))) return false;

        return true;
    }

    private static bool PassesDailyLimits(
        int teacherId, TimeWindow win,
        List<TimetableSlot> newSlots, SchedulingRequest req)
    {
        var dayStr      = win.Day.ToString();
        int slotsToday  = newSlots.Count(s => s.TeacherId == teacherId && s.Day == dayStr);
        return slotsToday < req.MaxSlotsPerTeacherPerDay;
    }

    private static int CountConsecutive(
        int teacherId, TimeWindow proposed,
        List<TimetableSlot> slots, SchedulingRequest req)
    {
        var slotSpan = TimeSpan.FromMinutes(req.SlotDurationMinutes);
        var dayStr   = proposed.Day.ToString();

        var times = slots
            .Where(s => s.TeacherId == teacherId && s.Day == dayStr)
            .Select(s => s.StartTime.ToTimeSpan())
            .Append(proposed.Start)
            .OrderBy(t => t)
            .ToList();

        int maxRun = 1, run = 1;
        for (int i = 1; i < times.Count; i++)
        {
            run = times[i] - times[i - 1] == slotSpan ? run + 1 : 1;
            maxRun = Math.Max(maxRun, run);
        }
        return maxRun;
    }

    // ──────────────────────────────────────────────────────────
    //  FIX 4 — Soft penalty (StartHour-relative S4)
    // ──────────────────────────────────────────────────────────

    private static double ComputeSoftPenalty(
        AssignmentInfo      asgn,
        int                 teacherId,
        int                 roomId,
        TimeWindow          win,
        List<TimetableSlot> newSlots,
        SchedulingData      data,
        SchedulingRequest   req)
    {
        double penalty = 0;
        var dayStr = win.Day.ToString();

        // S1 – Room too small
        var room = data.Rooms.FirstOrDefault(r => r.RoomId == roomId);
        if (room != null && room.Capacity < asgn.ClassSize)
            penalty += 50 * (asgn.ClassSize - room.Capacity);

        // S2 – Teacher day overload
        if (teacherId > 0)
        {
            var dayCounts = newSlots
                .Where(s => s.TeacherId == teacherId)
                .GroupBy(s => s.Day)
                .ToDictionary(g => g.Key, g => g.Count());

            int todayCount = dayCounts.GetValueOrDefault(dayStr, 0);
            double avg     = dayCounts.Count > 0 ? dayCounts.Values.Average() : 0;
            if (todayCount > avg + 1) penalty += 10 * (todayCount - avg);
        }

        // S3 – Gap in class schedule
        var classToday = newSlots
            .Where(s => s.ClassBatchId == asgn.ClassId && s.Day == dayStr)
            .OrderBy(s => s.StartTime)
            .ToList();

        if (classToday.Any())
        {
            var lastEnd = classToday.Last().EndTime.ToTimeSpan();
            var gap     = win.Start - lastEnd;
            if (gap > TimeSpan.Zero)
                penalty += gap.TotalMinutes * 0.5;
        }

        // S4 – FIX: relative to StartHour so 9 AM = 0, not 4.5
        penalty += (win.Start.TotalHours - req.StartHour) * 0.5;

        return penalty;
    }

    // ──────────────────────────────────────────────────────────
    //  Slot builder
    // ──────────────────────────────────────────────────────────

    private static TimetableSlot BuildSlot(
        AssignmentInfo asgn, int teacherId, int roomId,
        TimeWindow win, SchedulingRequest req) => new()
    {
        SubjectId    = asgn.SubjectId > 0 ? asgn.SubjectId : null,
        TeacherId    = teacherId       > 0 ? teacherId       : null,
        ClassBatchId = asgn.ClassId,
        RoomId       = roomId          > 0 ? roomId          : null,
        Day          = win.Day.ToString(),
        StartTime    = TimeOnly.FromTimeSpan(win.Start),
        EndTime      = TimeOnly.FromTimeSpan(win.End),
        SemesterId   = req.SemesterId ?? 0,
        CreatedAt    = DateTime.UtcNow
    };

    // ──────────────────────────────────────────────────────────
    //  Helpers
    // ──────────────────────────────────────────────────────────

    private static void RecordSoftViolation(
        AssignmentInfo asgn, double penalty,
        SchedulingResult result, SchedulingData data)
    {
        var subject = data.SubjectNames.GetValueOrDefault(asgn.SubjectId, $"Subject {asgn.SubjectId}");
        var cls     = data.Classes.GetValueOrDefault(asgn.ClassId)?.BatchName ?? $"Class {asgn.ClassId}";

        result.Violations.Add(new SchedulingViolation
        {
            Type        = "SoftConstraint",
            Description = $"Non-ideal slot assigned for {subject} in {cls}",
            Details     = $"Soft penalty score: {penalty:F1}. Consider manual adjustment."
        });
    }

    private static void EnsureClassSummary(
        SchedulingResult result, AssignmentInfo asgn, SchedulingData data)
    {
        if (!result.ClassSummaries.Any(s => s.ClassId == asgn.ClassId))
            result.ClassSummaries.Add(new ClassSchedulingSummary
            {
                ClassId   = asgn.ClassId,
                ClassName = data.Classes.GetValueOrDefault(asgn.ClassId)?.BatchName ?? $"Class {asgn.ClassId}"
            });
    }
}

// ──────────────────────────────────────────────────────────
//  Internal working models
// ──────────────────────────────────────────────────────────

internal class SchedulingData
{
    public List<AssignmentInfo>             Assignments    { get; init; } = [];
    public List<RoomInfo>                   Rooms          { get; init; } = [];
    public Dictionary<int, ClassBatch>      Classes        { get; init; } = [];
    public Dictionary<int, List<int>>       TeachersByDept { get; init; } = [];
    public Dictionary<int, string>          SubjectNames   { get; init; } = [];
    public Dictionary<int, string>          TeacherNames   { get; init; } = [];
    public int                              SemesterId     { get; init; }
    public int                              AcademicYearId { get; init; }
}

internal class AssignmentInfo
{
    public int AssignmentId        { get; set; }
    public int SubjectId           { get; set; }
    public int ClassId             { get; set; }
    public int ClassSize           { get; set; }
    public int DepartmentId        { get; set; }
    public int WeeklySlotsRequired { get; set; } = 1;
    // TeacherId and RoomId are NO LONGER stored here — chosen at slot time
}

internal class RoomInfo
{
    public int    RoomId   { get; set; }
    public string Name     { get; set; } = string.Empty;
    public int    Capacity { get; set; }
}

internal record TimeWindow(DayOfWeek Day, TimeSpan Start, TimeSpan End);

internal class CommittedSlot
{
    public int       TeacherId { get; set; }
    public int       RoomId    { get; set; }
    public int       ClassId   { get; set; }
    public DayOfWeek Day       { get; set; }
    public TimeSpan  StartTime { get; set; }
    public TimeSpan  EndTime   { get; set; }
}