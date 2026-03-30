namespace Plannify.Application.Contracts;

// ──────────────────────────────────────────────────────────
//  Request
// ──────────────────────────────────────────────────────────

public class SchedulingRequest
{
    /// <summary>Required. Academic year scope.</summary>
    public int AcademicYearId { get; set; }

    /// <summary>Required. Semester to schedule. Must be selected before generation.</summary>
    public int? SemesterId { get; set; }

    /// <summary>Optional. Limit generation to one class; null = all classes in semester.</summary>
    public int? ClassId { get; set; }

    /// <summary>Delete all existing timetable slots for the scope before regenerating.</summary>
    public bool ClearExisting { get; set; } = false;

    /// <summary>Earliest hour (24h) classes may start. Default 9.</summary>
    public int StartHour { get; set; } = 9;

    /// <summary>Latest hour (24h) by which all classes must end. Default 17.</summary>
    public int EndHour { get; set; } = 17;

    /// <summary>Duration of each timetable slot in minutes. Default 60.</summary>
    public int SlotDurationMinutes { get; set; } = 60;

    /// <summary>Days of week the institution operates. Default Mon-Fri.</summary>
    public DayOfWeek[] WorkingDays { get; set; } =
    [
        DayOfWeek.Monday,
        DayOfWeek.Tuesday,
        DayOfWeek.Wednesday,
        DayOfWeek.Thursday,
        DayOfWeek.Friday
    ];

    /// <summary>Maximum consecutive slots any teacher may teach without a break.</summary>
    public int MaxConsecutiveSlotsPerTeacher { get; set; } = 3;

    /// <summary>Maximum teaching slots per teacher per day.</summary>
    public int MaxSlotsPerTeacherPerDay { get; set; } = 6;
}

// ──────────────────────────────────────────────────────────
//  Result
// ──────────────────────────────────────────────────────────

public class SchedulingResult
{
    public bool Success { get; set; }

    /// <summary>Total timetable slot records created / updated.</summary>
    public int SlotsGenerated { get; set; }

    /// <summary>Count of hard-constraint violations (unscheduled assignments).</summary>
    public int ConflictsDetected { get; set; }

    /// <summary>All violations, both hard and soft.</summary>
    public List<SchedulingViolation> Violations { get; set; } = [];

    /// <summary>Human-readable status / error lines.</summary>
    public List<string> Messages { get; set; } = [];

    /// <summary>Detailed per-class scheduling outcomes.</summary>
    public List<ClassSchedulingSummary> ClassSummaries { get; set; } = [];
}

public class SchedulingViolation
{
    /// <summary>"HardConstraint" or "SoftConstraint"</summary>
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Details { get; set; }
}

public class ClassSchedulingSummary
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public int AssignmentsTotal { get; set; }
    public int AssignmentsScheduled { get; set; }
    public int AssignmentsFailed { get; set; }
}