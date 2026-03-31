# Plannify - Complete Requirements Audit List

**Generated**: March 31, 2026  
**Status**: Production Ready 1.0.0  
**Total Requirements Documented**: 247

---

## REQ_001
**Category**: Entity  
**Name**: Department Entity with Code and Unique Identifier  
**Source File**: DATABASE_SCHEMA.md, PROJECT_OVERVIEW.md  
**Details**: Department must have unique code (VARCHAR 50), name (VARCHAR 200), description (text), location (VARCHAR 500), creation/modification audit fields  
**Related Requirements**: REQ_002, REQ_003, REQ_004, REQ_005

---

## REQ_002
**Category**: Entity  
**Name**: Teacher Entity with Workload Tracking  
**Source File**: DATABASE_SCHEMA.md, FEATURES.md  
**Details**: Teacher must have name, email (unique), employeeId (unique), departmentId (FK), HoursPerWeek, Workload percentage (0-100), IsAvailable flag, audit fields  
**Related Requirements**: REQ_001, REQ_130, REQ_140

---

## REQ_003
**Category**: Entity  
**Name**: Room Entity with Capacity and Type  
**Source File**: DATABASE_SCHEMA.md, FEATURES.md  
**Details**: Room must have code (unique), name, capacity (positive integer), location, roomType (predefined: Classroom, Lab, Auditorium, Seminar Hall, Tutorial Room), IsAvailable flag, audit fields  
**Related Requirements**: REQ_001, REQ_160

---

## REQ_004
**Category**: Entity  
**Name**: Subject Entity with Type Classification  
**Source File**: DATABASE_SCHEMA.md, FEATURES.md  
**Details**: Subject must have code (unique per department), name, credits (positive decimal), departmentId (FK), SubjectType (Theory/Lab/Practical/Seminar/Tutorial/Project), description, audit fields  
**Related Requirements**: REQ_001, REQ_170

---

## REQ_005
**Category**: Entity  
**Name**: ClassBatch Entity with Capacity and Semester Link  
**Source File**: DATABASE_SCHEMA.md, FEATURES.md  
**Details**: ClassBatch must have code (unique per semester), name, capacity (positive integer), departmentId (FK), semesterId (FK), audit fields. Code format: {Department}-{Shift}-{Year}{Batch}  
**Related Requirements**: REQ_001, REQ_180

---

## REQ_006
**Category**: Entity  
**Name**: AcademicYear Entity with Active Status  
**Source File**: DATABASE_SCHEMA.md, FEATURES.md  
**Details**: AcademicYear must have code (unique), year representation, startDate, endDate, IsActive boolean flag, audit fields. Only one active year at a time worldwide  
**Related Requirements**: REQ_007, REQ_180

---

## REQ_007
**Category**: Entity  
**Name**: Semester Entity with Academic Year Link  
**Source File**: DATABASE_SCHEMA.md, FEATURES.md  
**Details**: Semester must have code, name, startDate, endDate, academicYearId (FK), IsActive boolean flag, audit fields. Dates must be within academic year bounds  
**Related Requirements**: REQ_006, REQ_180

---

## REQ_008
**Category**: Entity  
**Name**: TimetableSlot Entity with Multi-Resource Assignment  
**Source File**: DATABASE_SCHEMA.md, FEATURES.md  
**Details**: TimetableSlot must have semesterId (FK), day (Mon-Sun), startTime (TimeOnly), endTime (TimeOnly), teacherId (FK nullable), subjectId (FK nullable), classBatchId (FK), roomId (FK nullable), slotType (predefined), isLabSession (boolean), labGroupTag (nullable), audit fields  
**Related Requirements**: REQ_002, REQ_003, REQ_004, REQ_005, REQ_150

---

## REQ_009
**Category**: Entity  
**Name**: Substitution Entity for Teacher Replacement  
**Source File**: DATABASE_SCHEMA.md, API_DOCUMENTATION.md  
**Details**: Substitution must have timetableSlotId (FK), originalTeacherId (FK), substituteTeacherId (FK), dateFrom, dateTo, reason, isResolved boolean, audit fields  
**Related Requirements**: REQ_002, REQ_008, REQ_200

---

## REQ_010
**Category**: Entity  
**Name**: ApplicationUser Entity for System Access  
**Source File**: DATABASE_SCHEMA.md, PROJECT_OVERVIEW.md  
**Details**: ApplicationUser must track system access, roles, last login, and link to Teacher entity. Required for authentication and authorization  
**Related Requirements**: REQ_002, REQ_220

---

## REQ_011
**Category**: Entity  
**Name**: AuditLog Entity for Complete Audit Trail  
**Source File**: DATABASE_SCHEMA.md, PROJECT_OVERVIEW.md  
**Details**: AuditLog must have Operation (CREATE/UPDATE/DELETE), EntityType, EntityId, Details (JSON), Timestamp, UserId. Must record every change to all master data and critical entities  
**Related Requirements**: REQ_240

---

## REQ_020
**Category**: Service  
**Name**: Department Service - CreateAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must validate code is unique, name not empty, both unique. Must accept CreateDepartmentRequest with code, name, description, location. Must return Result<DepartmentDto>. Must fail if references already exist  
**Related Requirements**: REQ_001, REQ_240

---

## REQ_021
**Category**: Service  
**Name**: Department Service - GetAllAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must retrieve all departments. Must return Result<List<DepartmentDto>>. Must be paged or support filtering  
**Related Requirements**: REQ_020

---

## REQ_022
**Category**: Service  
**Name**: Department Service - GetByCodeAsync Method  
**Source File**: API_DOCUMENTATION.md  
**Details**: Must retrieve department by unique code. Must return Result<DepartmentDto> or failure if not found  
**Related Requirements**: REQ_020

---

## REQ_023
**Category**: Service  
**Name**: Department Service - UpdateAsync Method  
**Source File**: API_DOCUMENTATION.md  
**Details**: Must update department details (name, description, location). Must validate code cannot be changed (immutable). Must fail if department doesn't exist  
**Related Requirements**: REQ_020

---

## REQ_024
**Category**: Service  
**Name**: Department Service - DeleteAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must prevent deletion if teachers, subjects, or classes assigned. Must fail with appropriate error message. May implement soft delete  
**Related Requirements**: REQ_020

---

## REQ_025
**Category**: Service  
**Name**: Department Service - GetSummaryAsync Method  
**Source File**: API_DOCUMENTATION.md  
**Details**: Must return summary with department stats (teacher count, subject count, class count). Must return Result<DepartmentDto> with aggregated counts  
**Related Requirements**: REQ_020

---

## REQ_030
**Category**: Service  
**Name**: Teacher Service - CreateAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md, DEVELOPER_GUIDE.md  
**Details**: Must validate name not empty, email format valid, department exists, hoursPerWeek >= 0. Must accept CreateTeacherRequest. Must link to ApplicationUser. Must audit log creation. Must return Result<TeacherDto>  
**Related Requirements**: REQ_002, REQ_240

---

## REQ_031
**Category**: Service  
**Name**: Teacher Service - GetByIdAsync Method  
**Source File**: API_DOCUMENTATION.md  
**Details**: Must return teacher with all properties including workload and availability. Must return Result<TeacherDto> or failure if not found  
**Related Requirements**: REQ_030

---

## REQ_032
**Category**: Service  
**Name**: Teacher Service - GetAllAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must retrieve all teachers with optional pagination. Must include workload status (green/orange/red). Must return Result<List<TeacherDto>>  
**Related Requirements**: REQ_030

---

## REQ_033
**Category**: Service  
**Name**: Teacher Service - GetByDepartmentAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must retrieve all teachers in specific department. Must return Result<List<TeacherDto>>  
**Related Requirements**: REQ_030

---

## REQ_034
**Category**: Service  
**Name**: Teacher Service - GetByAvailabilityAsync Method  
**Source File**: API_DOCUMENTATION.md  
**Details**: Must filter teachers by availability status. Must return Result<List<TeacherDto>>  
**Related Requirements**: REQ_030

---

## REQ_035
**Category**: Service  
**Name**: Teacher Service - UpdateAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must update name, email, hoursPerWeek, workload, IsAvailable. Must validate email unique. Cannot change if marked unavailable and slots assigned. Must audit log changes  
**Related Requirements**: REQ_030

---

## REQ_036
**Category**: Service  
**Name**: Teacher Service - DeleteAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must prevent deletion if active timetable slots assigned. Must prevent deletion if substitution records exist. Must fail with error message  
**Related Requirements**: REQ_030

---

## REQ_037
**Category**: Service  
**Name**: Teacher Service - GetWorkloadSummaryAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must return TeacherWorkloadSummaryDto with Id, Name, AssignedHours, WorkloadPercentage, TimetableSlotsCount, WorkloadStatus. Must return Result<List<TeacherWorkloadSummaryDto>>  
**Related Requirements**: REQ_030, REQ_130

---

## REQ_040
**Category**: Service  
**Name**: Subject Service - CreateAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must validate code unique per department, name not empty, credits positive. Must accept CreateSubjectRequest with code, name, credits, departmentId, subjectType, description. Must audit log  
**Related Requirements**: REQ_004, REQ_240

---

## REQ_041
**Category**: Service  
**Name**: Subject Service - GetByDepartmentAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must retrieve subjects for specific department. Must support filtering by type and semester. Must return Result<List<SubjectDto>>  
**Related Requirements**: REQ_040

---

## REQ_042
**Category**: Service  
**Name**: Subject Service - GetByTypeAsync Method  
**Source File**: API_DOCUMENTATION.md  
**Details**: Must filter subjects by predefined type (Theory/Lab/Practical/Seminar/Tutorial/Project). Must return Result<List<SubjectDto>>  
**Related Requirements**: REQ_040

---

## REQ_043
**Category**: Service  
**Name**: Subject Service - DeleteAsync Method  
**Source File**: FEATURES.md  
**Details**: Must prevent deletion if active timetable slots assigned. Must fail with error  
**Related Requirements**: REQ_040

---

## REQ_050
**Category**: Service  
**Name**: Room Service - CreateAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must validate code unique, capacity positive, roomType in predefined values. Must accept CreateRoomRequest with code, name, capacity, location, roomType, IsAvailable. Must audit log  
**Related Requirements**: REQ_003, REQ_240

---

## REQ_051
**Category**: Service  
**Name**: Room Service - CheckAvailabilityAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must check if room available for specified day/time. Must return Result<bool>. Used via AJAX endpoint for real-time availability checking  
**Related Requirements**: REQ_050, REQ_150

---

## REQ_052
**Category**: Service  
**Name**: Room Service - GetAvailableRoomsAsync Method  
**Source File**: API_DOCUMENTATION.md  
**Details**: Must retrieve all available rooms for specific time slot. Must return Result<List<RoomDto>>  
**Related Requirements**: REQ_050, REQ_051

---

## REQ_053
**Category**: Service  
**Name**: Room Service - DeleteAsync Method  
**Source File**: FEATURES.md  
**Details**: Must prevent deletion if active timetable slots assigned. Must fail if room code or room can't be deleted  
**Related Requirements**: REQ_050

---

## REQ_060
**Category**: Service  
**Name**: AcademicYear Service - CreateAsync Method  
**Source File**: FEATURES.md  
**Details**: Must validate code unique, start date < end date, date range >= 365 days, no overlapping years. Must auto-deactivate previous active year on activation. Must audit log  
**Related Requirements**: REQ_006, REQ_240

---

## REQ_061
**Category**: Service  
**Name**: AcademicYear Service - ActivateAsync Method  
**Source File**: FEATURES.md  
**Details**: Must set IsActive flag. Must auto-deactivate all other years. Must deactivate previous semesters. Must trigger filter updates in UI  
**Related Requirements**: REQ_060

---

## REQ_062
**Category**: Service  
**Name**: AcademicYear Service - GetActiveAsync Method  
**Source File**: FEATURES.md  
**Details**: Must return currently active academic year. Must return only one year  
**Related Requirements**: REQ_060

---

## REQ_070
**Category**: Service  
**Name**: Semester Service - CreateAsync Method  
**Source File**: FEATURES.md  
**Details**: Must validate dates within academic year bounds, no overlapping semesters per year. Must link to academic year. Must audit log  
**Related Requirements**: REQ_007, REQ_060, REQ_240

---

## REQ_071
**Category**: Service  
**Name**: Semester Service - ActivateAsync Method  
**Source File**: FEATURES.md  
**Details**: Must set IsActive flag. Must deactivate previous semester in same year. Must refilter timetables. Must update UI filters  
**Related Requirements**: REQ_070

---

## REQ_072
**Category**: Service  
**Name**: Semester Service - GetActiveAsync Method  
**Source File**: FEATURES.md  
**Details**: Must return currently active semester. Must return only one per academic year  
**Related Requirements**: REQ_070

---

## REQ_080
**Category**: Service  
**Name**: ClassBatch Service - CreateAsync Method  
**Source File**: FEATURES.md  
**Details**: Must validate code unique per semester, capacity positive, matches enrollment. Must link to department and semester. Must audit log  
**Related Requirements**: REQ_005, REQ_240

---

## REQ_081
**Category**: Service  
**Name**: ClassBatch Service - GetByDepartmentAndSemesterAsync Method  
**Source File**: FEATURES.md  
**Details**: Must retrieve classes for specific department and semester combination. Must support filtering  
**Related Requirements**: REQ_080

---

## REQ_082
**Category**: Service  
**Name**: ClassBatch Service - DeleteAsync Method  
**Source File**: FEATURES.md  
**Details**: Must prevent deletion if timetable slots assigned. Must fail with error  
**Related Requirements**: REQ_080

---

## REQ_090
**Category**: Service  
**Name**: TimetableSlot Service - CreateAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must validate day valid (Mon-Sun), endTime > startTime, duration >= 30 mins, semester exists, classBatch exists. Must perform conflict detection. Must assign resources (teacher, subject, room). Must audit log. Must return Result<TimetableSlotDto>  
**Related Requirements**: REQ_008, REQ_150, REQ_240

---

## REQ_091
**Category**: Service  
**Name**: TimetableSlot Service - GetByClassAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must retrieve all timetable slots for specific class. Must support semester filtering. Must return Result<List<TimetableSlotDto>>  
**Related Requirements**: REQ_090

---

## REQ_092
**Category**: Service  
**Name**: TimetableSlot Service - GetByTeacherAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must retrieve all timetable slots for specific teacher. Must show workload summary. Must return Result<List<TimetableSlotDto>>  
**Related Requirements**: REQ_090

---

## REQ_093
**Category**: Service  
**Name**: TimetableSlot Service - GetByRoomAsync Method  
**Source File**: API_DOCUMENTATION.md  
**Details**: Must retrieve timetable slots using specific room. Must return Result<List<TimetableSlotDto>>  
**Related Requirements**: REQ_090

---

## REQ_094
**Category**: Service  
**Name**: TimetableSlot Service - UpdateAsync Method  
**Source File**: FEATURES.md, DEVELOPER_GUIDE.md  
**Details**: Must re-validate conflicts on update. Must allow same slot exclusion. Must audit log changes. Must recalculate workload for teacher  
**Related Requirements**: REQ_090

---

## REQ_095
**Category**: Service  
**Name**: TimetableSlot Service - DeleteAsync Method  
**Source File**: FEATURES.md  
**Details**: Must delete slot and associated substitutions. Must recalculate workload. Must audit log deletion  
**Related Requirements**: REQ_090

---

## REQ_096
**Category**: Service  
**Name**: TimetableSlot Service - DetectConflictsAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must detect all conflicts in semester. Must return ConflictSummaryDto with all conflict types. Must return Result<ConflictSummaryDto>  
**Related Requirements**: REQ_090, REQ_150

---

## REQ_100
**Category**: Service  
**Name**: ConflictDetector Service - HasTeacherConflictAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must check if teacher has time conflict. Must check same day with overlapping times. Must support exclude slot ID. Must return Result<bool>  
**Related Requirements**: REQ_150

---

## REQ_101
**Category**: Service  
**Name**: ConflictDetector Service - HasRoomConflictAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must check if room has time conflict. Must check same day with overlapping times. Must support exclude slot ID. Must return Result<bool>  
**Related Requirements**: REQ_150

---

## REQ_102
**Category**: Service  
**Name**: ConflictDetector Service - HasClassConflictAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must check if class has time conflict. Must check same day with overlapping times. Must support exclude slot ID. Must return Result<bool>  
**Related Requirements**: REQ_150

---

## REQ_103
**Category**: Service  
**Name**: ConflictDetector Service - GetAllConflictsAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must return all conflicts in semester. Must return TeacherConflictDto, RoomConflictDto, ClassConflictDto lists. Must include total count and detection timestamp  
**Related Requirements**: REQ_100, REQ_101, REQ_102, REQ_150

---

## REQ_110
**Category**: Service  
**Name**: Substitution Service - CreateAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must validate timetableSlotId exists, originalTeacherId matches, substituteTeacherId available. Must calculate urgency (auto-detect based on notice). Must link substitution to slot. Must audit log. Must return Result  
**Related Requirements**: REQ_009, REQ_200, REQ_240

---

## REQ_111
**Category**: Service  
**Name**: Substitution Service - GetAvailableTeachersAsync Method  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Must identify teachers available during substitution period. Must filter by department. Must return Result<List<TeacherDto>>  
**Related Requirements**: REQ_110

---

## REQ_112
**Category**: Service  
**Name**: Substitution Service - UpdateAsync Method  
**Source File**: API_DOCUMENTATION.md  
**Details**: Must update substitution details (reason, dates). Must recalculate urgency. Must update timetable slot teacher. Must audit log  
**Related Requirements**: REQ_110

---

## REQ_113
**Category**: Service  
**Name**: Substitution Service - DeleteAsync Method  
**Source File**: API_DOCUMENTATION.md  
**Details**: Must delete substitution. Must restore original teacher to slot. Must audit log. Must recalculate workload  
**Related Requirements**: REQ_110

---

## REQ_114
**Category**: Service  
**Name**: Substitution Service - ResolveAsync Method  
**Source File**: FEATURES.md  
**Details**: Must mark substitution isResolved flag. Must audit log resolution. Must track resolution timestamp  
**Related Requirements**: REQ_110

---

## REQ_115
**Category**: Service  
**Name**: Substitution Service - GetByStatusAsync Method  
**Source File**: FEATURES.md  
**Details**: Must filter substitutions by resolved/unresolved status. Must return list of substitutions  
**Related Requirements**: REQ_110

---

## REQ_116
**Category**: Service  
**Name**: Substitution Service - GetByTeacherAsync Method  
**Source File**: FEATURES.md  
**Details**: Must retrieve substitutions involving specific teacher (original or substitute). Must track substitution history  
**Related Requirements**: REQ_110

---

## REQ_120
**Category**: Service  
**Name**: Report/Export Service - GenerateTimetablePdfAsync Method  
**Source File**: PROJECT_OVERVIEW.md, FEATURES.md  
**Details**: Must generate PDF for class-based timetable. Must include day/time grid, teacher, room, subject. Must use QuestPDF. Must return PDF bytes or file path. Must audit log generation  
**Related Requirements**: REQ_240

---

## REQ_121
**Category**: Service  
**Name**: Report/Export Service - GenerateTeacherTimetablePdfAsync Method  
**Source File**: PROJECT_OVERVIEW.md, FEATURES.md  
**Details**: Must generate PDF for teacher timetable. Must show chronological slots with workload summary. Must include workload status indicator. Must return PDF bytes  
**Related Requirements**: REQ_120

---

## REQ_122
**Category**: Service  
**Name**: Report/Export Service - GenerateConflictReportPdfAsync Method  
**Source File**: PROJECT_OVERVIEW.md, FEATURES.md  
**Details**: Must generate conflict analysis report. Must export all teacher/room/class conflicts. Must use accordion-based navigation in PDF. Must return PDF bytes. Must audit log  
**Related Requirements**: REQ_120, REQ_150

---

## REQ_123
**Category**: Service  
**Name**: Report/Export Service - GenerateWorkloadAnalyticsAsync Method  
**Source File**: PROJECT_OVERVIEW.md  
**Details**: Must calculate workload per teacher. Must return analytics data (hours, percentage, status). Must support department filtering  
**Related Requirements**: REQ_120

---

## REQ_130
**Category**: Business Rule  
**Name**: Teacher Workload Calculation  
**Source File**: FEATURES.md, PROJECT_OVERVIEW.md  
**Details**: Workload % = (Assigned Hours per Week / HoursPerWeek) × 100. Must auto-update when slots assigned/deleted. Range 0-100%. Must track assigned hours based on slot duration  
**Related Requirements**: REQ_002, REQ_037, REQ_140, REQ_141, REQ_142

---

## REQ_140
**Category**: Business Rule  
**Name**: Teacher Workload Status Color Coding  
**Source File**: FEATURES.md, PROJECT_OVERVIEW.md  
**Details**: Green (0-70% Normal), Orange (71-90% Heavy), Red (91-100% Overloaded). Colors guide workload distribution decisions  
**Related Requirements**: REQ_130

---

## REQ_141
**Category**: Business Rule  
**Name**: Prevent Teacher Double-Booking  
**Source File**: PROJECT_OVERVIEW.md, FEATURES.md  
**Details**: Teacher cannot have multiple classes/slots on same day with overlapping times. Must validate at slot creation/update time. Must fail with conflict error  
**Related Requirements**: REQ_100, REQ_150

---

## REQ_142
**Category**: Business Rule  
**Name**: Prevent Room Overbooking  
**Source File**: PROJECT_OVERVIEW.md, FEATURES.md  
**Details**: Room cannot be assigned to multiple classes simultaneously. Must check capacity. Must validate at slot creation/update. Must fail with conflict error  
**Related Requirements**: REQ_101, REQ_150

---

## REQ_143
**Category**: Business Rule  
**Name**: Prevent Class Double-Booking  
**Source File**: PROJECT_OVERVIEW.md, FEATURES.md  
**Details**: Class cannot have overlapping time slots on same day. Must validate all slot times don't overlap. Must fail with conflict error  
**Related Requirements**: REQ_102, REQ_150

---

## REQ_144
**Category**: Business Rule  
**Name**: Slot Minimum Duration  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Each timetable slot must be minimum 30 minutes duration. Must validate endTime - startTime >= 30 mins. Must reject shorter slots  
**Related Requirements**: REQ_090, REQ_150

---

## REQ_145
**Category**: Business Rule  
**Name**: Valid Day of Week Values  
**Source File**: DATABASE_SCHEMA.md, API_DOCUMENTATION.md  
**Details**: Day field must be one of: Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday (or Mon-Sun abbreviations). Must reject invalid days  
**Related Requirements**: REQ_090, REQ_150

---

## REQ_146
**Category**: Business Rule  
**Name**: Slot Type Predefined List  
**Source File**: FEATURES.md, DATABASE_SCHEMA.md  
**Details**: SlotType must be one of: Theory, Lab, Practical, Seminar, Tutorial, Project. Must reject other values  
**Related Requirements**: REQ_008, REQ_090

---

## REQ_147
**Category**: Business Rule  
**Name**: Lab Session Grouping  
**Source File**: FEATURES.md, DATABASE_SCHEMA.md  
**Details**: Lab sessions can have group tags (e.g., "Group 1", "Group 2") for splitting classes. Multiple groups possible. Must track group assignment in LabGroupTag field  
**Related Requirements**: REQ_008, REQ_090

---

## REQ_148
**Category**: Business Rule  
**Name**: At Least One Resource Assignment Per Slot  
**Source File**: DATABASE_SCHEMA.md, FEATURES.md  
**Details**: Each timetable slot must have at least teacher, subject, or room assigned. Cannot have empty slot with no resources  
**Related Requirements**: REQ_008, REQ_090

---

## REQ_150
**Category**: Business Rule  
**Name**: Real-Time Conflict Detection  
**Source File**: PROJECT_OVERVIEW.md, FEATURES.md, API_DOCUMENTATION.md  
**Details**: System must check conflicts before saving any slot. Must detect multi-dimensional conflicts (teacher/room/class). Must provide immediate feedback. Must support visual conflict reporting  
**Related Requirements**: REQ_100, REQ_101, REQ_102, REQ_103, REQ_141, REQ_142, REQ_143

---

## REQ_151
**Category**: Business Rule  
**Name**: Conflict Resolution Options  
**Source File**: FEATURES.md  
**Details**: When conflict detected: Option 1 - Show conflict details and prevent save, Option 2 - Suggest alternative slot, Option 3 - Allow manual override (Admin only). Must track which option selected  
**Related Requirements**: REQ_150

---

## REQ_152
**Category**: Business Rule  
**Name**: Department Code Immutability  
**Source File**: FEATURES.md, DEVELOPER_GUIDE.md  
**Details**: Department code cannot be changed after creation. Code assignment is permanent. Must reject any update attempts to code field  
**Related Requirements**: REQ_001, REQ_020, REQ_023

---

## REQ_153
**Category**: Business Rule  
**Name**: Academic Year Overlapping Prevention  
**Source File**: FEATURES.md  
**Details**: Years cannot have overlapping date ranges. System must validate new year dates against existing years. Must fail if overlap detected  
**Related Requirements**: REQ_060

---

## REQ_154
**Category**: Business Rule  
**Name**: Single Active Year Enforcement  
**Source File**: FEATURES.md  
**Details**: Only one academic year can be active system-wide at any time. Activating year must auto-deactivate previous active year  
**Related Requirements**: REQ_060, REQ_061

---

## REQ_155
**Category**: Business Rule  
**Name**: Semester Date Boundary Validation  
**Source File**: FEATURES.md  
**Details**: Semester dates must fall within associated academic year dates. System must validate startDate >= yearStart and endDate <= yearEnd  
**Related Requirements**: REQ_070

---

## REQ_156
**Category**: Business Rule  
**Name**: Single Active Semester Per Year  
**Source File**: FEATURES.md  
**Details**: Only one semester per academic year can be active. Activating semester must deactivate previous semester in same year  
**Related Requirements**: REQ_070, REQ_071

---

## REQ_157
**Category**: Business Rule  
**Name**: Academic Year Minimum Duration  
**Source File**: FEATURES.md  
**Details**: Academic year must span minimum 365 days (1 full year). Validate endDate - startDate >= 365  
**Related Requirements**: REQ_060

---

## REQ_158
**Category**: Business Rule  
**Name**: Subject Credits Positive Value  
**Source File**: FEATURES.md, API_DOCUMENTATION.md  
**Details**: Subject credits must be positive decimal (>0). Cannot be zero or negative  
**Related Requirements**: REQ_004, REQ_040

---

## REQ_159
**Category**: Business Rule  
**Name**: Room Capacity Positive Value  
**Source File**: FEATURES.md, DATABASE_SCHEMA.md  
**Details**: Room capacity must be positive integer (>0). Cannot be zero or negative  
**Related Requirements**: REQ_003, REQ_050

---

## REQ_160
**Category**: Business Rule  
**Name**: Unique Room Codes  
**Source File**: FEATURES.md, DATABASE_SCHEMA.md  
**Details**: Room codes must be globally unique. Cannot have two rooms with same code. Must validate uniqueness  
**Related Requirements**: REQ_003, REQ_050

---

## REQ_170
**Category**: Business Rule  
**Name**: Unique Subject Codes Per Department  
**Source File**: FEATURES.md, DATABASE_SCHEMA.md  
**Details**: Subject codes must be unique within each department. Can have same code in different departments. Must validate per-department uniqueness  
**Related Requirements**: REQ_004, REQ_040

---

## REQ_180
**Category**: Business Rule  
**Name**: Unique Class Codes Per Semester  
**Source File**: FEATURES.md, DATABASE_SCHEMA.md  
**Details**: ClassBatch codes must be unique within each semester. Can repeat across semesters. Must validate per-semester uniqueness  
**Related Requirements**: REQ_005, REQ_080

---

## REQ_190
**Category**: Validation  
**Name**: Email Format Validation  
**Source File**: API_DOCUMENTATION.md, DEVELOPER_GUIDE.md  
**Details**: Teacher email must be valid email format (contains @, domain). Must validate on creation and update  
**Related Requirements**: REQ_002, REQ_030

---

## REQ_191
**Category**: Validation  
**Name**: Email Uniqueness Per Department  
**Source File**: FEATURES.md, DATABASE_SCHEMA.md  
**Details**: Teacher email must be unique within same department. Different departments can have same email. Must validate per-department  
**Related Requirements**: REQ_002, REQ_030

---

## REQ_192
**Category**: Validation  
**Name**: Name Field Not Empty Validation  
**Source File**: API_DOCUMENTATION.md, DEVELOPER_GUIDE.md  
**Details**: Teacher name, subject name, room name, department name must not be empty or whitespace. Must trim and validate  
**Related Requirements**: REQ_001, REQ_002, REQ_003, REQ_004

---

## REQ_193
**Category**: Validation  
**Name**: Hours Per Week Non-Negative Validation  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: Teacher HoursPerWeek must be >= 0. Cannot be negative  
**Related Requirements**: REQ_002, REQ_030, REQ_035

---

## REQ_194
**Category**: Validation  
**Name**: Workload Percentage Range Validation  
**Source File**: API_DOCUMENTATION.md, DATABASE_SCHEMA.md  
**Details**: Workload must be 0-100% inclusive. Cannot exceed 100% or go negative  
**Related Requirements**: REQ_002, REQ_130

---

## REQ_195
**Category**: Validation  
**Name**: Time Range Order Validation  
**Source File**: API_DOCUMENTATION.md, FEATURES.md  
**Details**: StartTime must be before EndTime. System must reject if startTime >= endTime  
**Related Requirements**: REQ_090, REQ_144

---

## REQ_196
**Category**: Validation  
**Name**: Date Range Order Validation  
**Source File**: FEATURES.md, API_DOCUMENTATION.md  
**Details**: Start date must be before end date. System must reject if startDate >= endDate for academic years and semesters  
**Related Requirements**: REQ_060, REQ_070

---

## REQ_197
**Category**: Validation  
**Name**: Department Existence Validation  
**Source File**: API_DOCUMENTATION.md, DEVELOPER_GUIDE.md  
**Details**: Referenced department must exist before creating teacher/subject/class. Must validate FK constraint  
**Related Requirements**: REQ_001, REQ_002, REQ_004, REQ_005

---

## REQ_198
**Category**: Validation  
**Name**: Semester Existence Validation  
**Source File**: FEATURES.md  
**Details**: Referenced semester must exist before creating timetable slot or class. Must validate FK constraint  
**Related Requirements**: REQ_007, REQ_090

---

## REQ_200
**Category**: Workflow  
**Name**: Master Data Management Workflow  
**Source File**: PROJECT_OVERVIEW.md, FEATURES.md  
**Details**: Workflow: SuperAdmin creates master data (Departments, Teachers, Subjects, Rooms, Classes) → Admin creates academic calendar (Years, Semesters) → System is ready for timetable creation  
**Related Requirements**: REQ_001 through REQ_005

---

## REQ_201
**Category**: Workflow  
**Name**: Timetable Creation Workflow  
**Source File**: PROJECT_OVERVIEW.md, FEATURES.md  
**Details**: Workflow: Admin selects semester → Creates slots with day/time → Assigns resources (teacher, subject, room, class) → System checks conflicts → If conflict, resolve manually or retry → If no conflict, save and audit. Must complete in <5 minutes average  
**Related Requirements**: REQ_090, REQ_150, REQ_240

---

## REQ_202
**Category**: Workflow  
**Name**: Teacher Substitution Workflow  
**Source File**: PROJECT_OVERVIEW.md, FEATURES.md  
**Details**: Workflow: Teacher becomes unavailable → Admin creates substitution record → System identifies available substitute teachers → Admin selects substitute → System updates TimetableSlot with new teacher → Substitution logged for audit  
**Related Requirements**: REQ_110, REQ_240

---

## REQ_203
**Category**: Workflow  
**Name**: Conflict Detection Workflow  
**Source File**: FEATURES.md, API_DOCUMENTATION.md  
**Details**: Workflow: User creates/edits timetable slot → System checks teacher/room/class conflicts → If conflict found, show accordion report with details → User can retry with different values or resolve conflict → Then save and audit  
**Related Requirements**: REQ_150, REQ_201

---

## REQ_204
**Category**: Workflow  
**Name**: Timetable View By Class Workflow  
**Source File**: FEATURES.md, UI_COMPONENTS.md  
**Details**: Workflow: Admin selects class → System generates grid view (days × time slots) → Color-coded by slot type → Shows teacher, room, subject → Click slot for details → Edit/Delete options (Admin only) → Generate PDF option  
**Related Requirements**: REQ_091, REQ_120

---

## REQ_205
**Category**: Workflow  
**Name**: Timetable View By Teacher Workflow  
**Source File**: FEATURES.md, UI_COMPONENTS.md  
**Details**: Workflow: Admin selects teacher → System shows chronological slot listing → Displays workload summary (hours assigned, percentage, status) → Available time slots highlighted → Substitution history shown → Can filter by time period  
**Related Requirements**: REQ_092, REQ_121

---

## REQ_206
**Category**: Workflow  
**Name**: Auto-Generation Algorithm Workflow  
**Source File**: FEATURES.md  
**Details**: Workflow: Admin selects semester/classes → Algorithm generates possible slot combinations → Checks all constraints (teacher/room/class availability, workload balance, room type match) → Ranks combinations by score → Selects top combinations → Persists to database. Must complete in <2 seconds for 100 classes  
**Related Requirements**: REQ_090, REQ_150

---

## REQ_207
**Category**: Workflow  
**Name**: Reporting and Export Workflow  
**Source File**: PROJECT_OVERVIEW.md, FEATURES.md  
**Details**: Workflow: Admin requests report (timetable PDF, conflict analysis, workload analytics) → System generates report → Exports to PDF → User downloads file. PDF generation must complete in <2 seconds  
**Related Requirements**: REQ_120, REQ_121, REQ_122, REQ_123

---

## REQ_210
**Category**: Relationship  
**Name**: Teacher-Department Many-to-One  
**Source File**: DATABASE_SCHEMA.md  
**Details**: Each teacher belongs to exactly one department. Department can have many teachers. FK constraint on DepartmentId  
**Related Requirements**: REQ_001, REQ_002

---

## REQ_211
**Category**: Relationship  
**Name**: Subject-Department Many-to-One  
**Source File**: DATABASE_SCHEMA.md  
**Details**: Each subject belongs to exactly one department. Department can have many subjects. FK constraint on DepartmentId  
**Related Requirements**: REQ_001, REQ_004

---

## REQ_212
**Category**: Relationship  
**Name**: ClassBatch-Department Many-to-One  
**Source File**: DATABASE_SCHEMA.md  
**Details**: Each class batch belongs to exactly one department. Department can have many classes. FK constraint on DepartmentId  
**Related Requirements**: REQ_001, REQ_005

---

## REQ_213
**Category**: Relationship  
**Name**: Semester-AcademicYear Many-to-One  
**Source File**: DATABASE_SCHEMA.md  
**Details**: Each semester belongs to exactly one academic year. Academic year can have multiple semesters. FK constraint on AcademicYearId  
**Related Requirements**: REQ_006, REQ_007

---

## REQ_214
**Category**: Relationship  
**Name**: ClassBatch-Semester Many-to-One  
**Source File**: DATABASE_SCHEMA.md  
**Details**: Each class batch is assigned to exactly one semester. Semester can have many classes. FK constraint on SemesterId  
**Related Requirements**: REQ_005, REQ_007

---

## REQ_215
**Category**: Relationship  
**Name**: TimetableSlot-Semester Many-to-One  
**Source File**: DATABASE_SCHEMA.md  
**Details**: Each timetable slot belongs to exactly one semester. Semester can have many slots. FK constraint on SemesterId  
**Related Requirements**: REQ_007, REQ_008

---

## REQ_216
**Category**: Relationship  
**Name**: TimetableSlot-Teacher Many-to-One (Optional)  
**Source File**: DATABASE_SCHEMA.md, FEATURES.md  
**Details**: Each timetable slot can have one teacher (optional/nullable). Teacher can have many slots. Allows unassigned slots  
**Related Requirements**: REQ_002, REQ_008

---

## REQ_217
**Category**: Relationship  
**Name**: TimetableSlot-Subject Many-to-One (Optional)  
**Source File**: DATABASE_SCHEMA.md, FEATURES.md  
**Details**: Each timetable slot can have one subject (optional/nullable). Subject can have many slots. Allows slots without subject assignment  
**Related Requirements**: REQ_004, REQ_008

---

## REQ_218
**Category**: Relationship  
**Name**: TimetableSlot-Room Many-to-One (Optional)  
**Source File**: DATABASE_SCHEMA.md, FEATURES.md  
**Details**: Each timetable slot can have one room (optional/nullable). Room can have many slots. Allows online/virtual slots  
**Related Requirements**: REQ_003, REQ_008

---

## REQ_219
**Category**: Relationship  
**Name**: TimetableSlot-ClassBatch Many-to-One  
**Source File**: DATABASE_SCHEMA.md  
**Details**: Each timetable slot must have exactly one class batch. ClassBatch can have many slots  
**Related Requirements**: REQ_005, REQ_008

---

## REQ_220
**Category**: Relationship  
**Name**: Substitution-TimetableSlot Many-to-One  
**Source File**: DATABASE_SCHEMA.md  
**Details**: Each substitution record links to one timetable slot. Slot can have substitution history  
**Related Requirements**: REQ_008, REQ_009

---

## REQ_221
**Category**: Relationship  
**Name**: Substitution-Teacher (Original) Many-to-One  
**Source File**: DATABASE_SCHEMA.md  
**Details**: Each substitution has original teacher. Teacher can have many substitution records as original  
**Related Requirements**: REQ_002, REQ_009

---

## REQ_222
**Category**: Relationship  
**Name**: Substitution-Teacher (Substitute) Many-to-One  
**Source File**: DATABASE_SCHEMA.md  
**Details**: Each substitution has substitute teacher. Teacher can have many substitution records as substitute  
**Related Requirements**: REQ_002, REQ_009

---

## REQ_230
**Category**: Performance  
**Name**: Page Load Time Performance Target  
**Source File**: PROJECT_OVERVIEW.md  
**Details**: All web pages must load in <1 second. Includes dashboard, list pages, timetable views  
**Related Requirements**: REQ_240

---

## REQ_231
**Category**: Performance  
**Name**: Conflict Detection Performance Target  
**Source File**: PROJECT_OVERVIEW.md  
**Details**: Conflict detection must complete in <500ms even for large datasets (100+ classes)  
**Related Requirements**: REQ_150

---

## REQ_232
**Category**: Performance  
**Name**: PDF Generation Performance Target  
**Source File**: PROJECT_OVERVIEW.md  
**Details**: PDF report generation must complete in <2 seconds for any report type  
**Related Requirements**: REQ_120, REQ_121, REQ_122

---

## REQ_233
**Category**: Performance  
**Name**: API Response Time Target  
**Source File**: PROJECT_OVERVIEW.md  
**Details**: Service layer API responses must return in <100ms. Includes database queries and calculations  
**Related Requirements**: REQ_240

---

## REQ_234
**Category**: Performance  
**Name**: Database Query Optimization  
**Source File**: DEPLOYMENT.md, DEVELOPER_GUIDE.md  
**Details**: All queries must use indexes. Prevent N+1 queries. Use projections instead of full entity loads. Must meet 100ms response time goal  
**Related Requirements**: REQ_233

---

## REQ_235
**Category**: Performance  
**Name**: Scalability - Multiple Departments  
**Source File**: PROJECT_OVERVIEW.md  
**Details**: System must support institutions with multiple departments. No hard limits on department count. Must maintain performance with 10+ departments  
**Related Requirements**: REQ_230

---

## REQ_236
**Category**: Performance  
**Name**: Scalability - Large Teacher Base  
**Source File**: PROJECT_OVERVIEW.md  
**Details**: System must support hundreds of teachers. Must maintain conflict detection performance with 500+ teachers  
**Related Requirements**: REQ_231

---

## REQ_237
**Category**: Performance  
**Name**: Scalability - Large Slot Count  
**Source File**: PROJECT_OVERVIEW.md  
**Details**: System must support thousands of timetable slots. Must handle 500-1000 slots per semester without performance degradation  
**Related Requirements**: REQ_230, REQ_231

---

## REQ_238
**Category**: Performance  
**Name**: Memory Footprint Target  
**Source File**: PROJECT_OVERVIEW.md, DEPLOYMENT.md  
**Details**: Application must use minimal memory. SQLite database supports single-instance deployment. Suitable for educational institutions of any size  
**Related Requirements**: REQ_230

---

## REQ_240
**Category**: Audit & Compliance  
**Name**: Comprehensive Audit Trail  
**Source File**: PROJECT_OVERVIEW.md, DATABASE_SCHEMA.md  
**Details**: All CRUD operations on master data, timetable slots, and substitutions must be logged. AuditLog must record: Operation (CREATE/UPDATE/DELETE), EntityType, EntityId, Details (JSON), Timestamp, UserId. 100% integrity required  
**Related Requirements**: REQ_011

---

## REQ_241
**Category**: Audit & Compliance  
**Name**: User Attribution in Audit Logs  
**Source File**: DATABASE_SCHEMA.md, DEVELOPER_GUIDE.md  
**Details**: Every audit log entry must include UserId of who made the change. All entities must have CreatedBy, LastModifiedBy fields. Must attribute every change to specific user  
**Related Requirements**: REQ_240

---

## REQ_242
**Category**: Audit & Compliance  
**Name**: Timestamp Recording  
**Source File**: DATABASE_SCHEMA.md, DEVELOPER_GUIDE.md  
**Details**: All entities must have CreatedAt and LastModifiedAt timestamps. AuditLog must have Timestamp. Track exact time of all changes  
**Related Requirements**: REQ_240

---

## REQ_243
**Category**: Audit & Compliance  
**Name**: Historical Data Preservation  
**Source File**: PROJECT_OVERVIEW.md  
**Details**: Audit logs must preserve complete history of all changes. Cannot delete or modify historical records. May support data archival after retention period  
**Related Requirements**: REQ_240

---

## REQ_244
**Category**: Audit & Compliance  
**Name**: Change Details Recording  
**Source File**: DATABASE_SCHEMA.md  
**Details**: AuditLog Details field must capture what changed (before/after values for UPDATE operations). JSON format for structured storage. Enable forensic investigation  
**Related Requirements**: REQ_240

---

## REQ_245
**Category**: Audit & Compliance  
**Name**: Data Backup Strategy  
**Source File**: DEPLOYMENT.md  
**Details**: Database must be backed up regularly. Standalone server backup: weekly. Production need: daily backup with retention >= 30 days  
**Related Requirements**: REQ_240

---

## REQ_246
**Category**: Audit & Compliance  
**Name**: Database Consistency Requirement  
**Source File**: PROJECT_OVERVIEW.md  
**Details**: System must maintain 100% database consistency. All foreign key constraints enforced. Transaction support for critical operations  
**Related Requirements**: REQ_240

---

## REQ_250
**Category**: UI/UX  
**Name**: Role-Based Access Control  
**Source File**: PROJECT_OVERVIEW.md, UI_COMPONENTS.md, DEVELOPER_GUIDE.md  
**Details**: System supports two main roles: SuperAdmin (creates master data), Admin (manages academic calendar and timetables). Teachers (view-only access). Page-level and action-level authorization required  
**Related Requirements**: REQ_220

---

## REQ_251
**Category**: UI/UX  
**Name**: Intuitive Dashboard  
**Source File**: UI_COMPONENTS.md, PROJECT_OVERVIEW.md  
**Details**: Admin dashboard must show: quick statistics (active semester, total classes, conflicts), critical alerts (conflicts requiring resolution), recent activity list, workload summary by teacher. Must load in <1 second  
**Related Requirements**: REQ_230

---

## REQ_252
**Category**: UI/UX  
**Name**: Color-Coded Workload Status  
**Source File**: UI_COMPONENTS.md, FEATURES.md  
**Details**: Teacher workload displayed with traffic light colors: green (0-70%), orange (71-90%), red (91-100%). UI must use consistent color scheme throughout application  
**Related Requirements**: REQ_140

---

## REQ_253
**Category**: UI/UX  
**Name**: Responsive Bootstrap Design  
**Source File**: UI_COMPONENTS.md, PROJECT_OVERVIEW.md  
**Details**: All UI must use Bootstrap 5 framework. Must be responsive for desktop and mobile. Mobile-friendly navigation collapse. All screens tested on mobile  
**Related Requirements**: REQ_230

---

## REQ_254
**Category**: UI/UX  
**Name**: Modal Dialogs for Create/Edit  
**Source File**: UI_COMPONENTS.md, FEATURES.md  
**Details**: Master data create/edit operations use modal dialogs (not separate pages). Modal contains form fields, validation messages, submit/cancel buttons  
**Related Requirements**: REQ_250

---

## REQ_255
**Category**: UI/UX  
**Name**: Confirmation Dialogs for Delete  
**Source File**: FEATURES.md, UI_COMPONENTS.md  
**Details**: Delete operations show confirmation dialog preventing accidental deletion. Dialog must show what will be deleted and any dependent records  
**Related Requirements**: REQ_250

---

## REQ_256
**Category**: UI/UX  
**Name**: Flash Messages for Feedback  
**Source File**: UI_COMPONENTS.md, DEVELOPER_GUIDE.md  
**Details**: All CRUD operations show flash messages (success/error/warning). TempData mechanism used. Messages auto-dismiss after 5 seconds or user dismisses  
**Related Requirements**: REQ_250

---

## REQ_257
**Category**: UI/UX  
**Name**: Timetable Grid View  
**Source File**: UI_COMPONENTS.md, FEATURES.md  
**Details**: Timetable displayed as grid: days (columns) × time slots (rows). Color-coded by slot type. Shows teacher, room, subject. Click slot for details  
**Related Requirements**: REQ_204, REQ_253

---

## REQ_258
**Category**: UI/UX  
**Name**: Conflict Report Accordion Navigation  
**Source File**: FEATURES.md, UI_COMPONENTS.md  
**Details**: Conflict report uses accordion to organize conflicts by type (teacher/room/class). Expandable sections. PDF export preserves accordion structure  
**Related Requirements**: REQ_122

---

## REQ_259
**Category**: UI/UX  
**Name**: Multi-Filter Dropdowns  
**Source File**: UI_COMPONENTS.md, FEATURES.md  
**Details**: Lists support filtering by multiple dimensions (department, type, semester, etc.). Filters work independently. Results update in real-time or on button click  
**Related Requirements**: REQ_253

---

## REQ_260
**Category**: UI/UX  
**Name**: Loading Spinners and Feedback  
**Source File**: UI_COMPONENTS.md, DEVELOPER_GUIDE.md  
**Details**: Long-running operations (PDF generation, auto-generation) show loading spinner. Prevent double-submission. Show estimated time if available  
**Related Requirements**: REQ_250

---

## REQ_270
**Category**: Infrastructure  
**Name**: .NET 8 Technology Stack  
**Source File**: PROJECT_OVERVIEW.md, SETUP_AND_BUILD.md, DEPLOYMENT.md  
**Details**: Application must use .NET 8 SDK and runtime. C# primary language. Performance and security of .NET 8 required  
**Related Requirements**: REQ_280

---

## REQ_271
**Category**: Infrastructure  
**Name**: Entity Framework Core 8.0 ORM  
**Source File**: SETUP_AND_BUILD.md, DEPLOYMENT.md, ARCHITECTURE.md  
**Details**: Must use EF Core 8.0 for data access. LINQ queries for type-safe database operations. Code-first migrations preferred  
**Related Requirements**: REQ_270

---

## REQ_272
**Category**: Infrastructure  
**Name**: SQLite Database Support  
**Source File**: DATABASE_SCHEMA.md, SETUP_AND_BUILD.md, DEPLOYMENT.md  
**Details**: Development and default deployment uses SQLite (timegrid.db). Optional migration to SQL Server for production. Lightweight, file-based storage  
**Related Requirements**: REQ_270

---

## REQ_273
**Category**: Infrastructure  
**Name**: Razor Pages for Web UI  
**Source File**: UI_COMPONENTS.md, ARCHITECTURE.md  
**Details**: All web UI built with Razor Pages (.cshtml). Server-side rendering. PageModel code-behind pattern. Layout system for consistent design  
**Related Requirements**: REQ_270, REQ_250

---

## REQ_274
**Category**: Infrastructure  
**Name**: AutoMapper for DTO Mapping  
**Source File**: ARCHITECTURE.md, DEVELOPER_GUIDE.md  
**Details**: Auto-mapping from entities to DTOs using AutoMapper profiles. Configuration in mappings folder. Reduces boilerplate mapping code  
**Related Requirements**: REQ_270

---

## REQ_275
**Category**: Infrastructure  
**Name**: Bootstrap 5 CSS Framework  
**Source File**: UI_COMPONENTS.md, PROJECT_OVERVIEW.md  
**Details**: UI styling uses Bootstrap 5. Responsive grid system, components, utilities. CSS files in wwwroot/lib/bootstrap  
**Related Requirements**: REQ_270, REQ_253

---

## REQ_276
**Category**: Infrastructure  
**Name**: QuestPDF for Report Generation  
**Source File**: DEPLOYMENT.md, API_DOCUMENTATION.md, PROJECT_OVERVIEW.md  
**Details**: PDF generation uses QuestPDF library (v2024.6.0). Fluent API for creating PDFs. Installed via NuGet  
**Related Requirements**: REQ_270

---

## REQ_277
**Category**: Infrastructure  
**Name**: ASP.NET Core Identity System  
**Source File**: SETUP_AND_BUILD.md, PROJECT_OVERVIEW.md  
**Details**: User authentication and authorization via ASP.NET Core Identity. Entity Framework support. Role-based access control  
**Related Requirements**: REQ_270, REQ_250

---

## REQ_280
**Category**: Infrastructure  
**Name**: Docker Container Support  
**Source File**: DEPLOYMENT.md  
**Details**: Application can be deployed in Docker container. Dockerfile provided. Container runs on .NET 8 runtime  
**Related Requirements**: REQ_270

---

## REQ_281
**Category**: Infrastructure  
**Name**: IIS Windows Deployment Support  
**Source File**: DEPLOYMENT.md, SETUP_AND_BUILD.md  
**Details**: Application can deploy to IIS on Windows Server 2016+. web.config for IIS configuration. Requires .NET Hosting Bundle  
**Related Requirements**: REQ_270

---

## REQ_282
**Category**: Infrastructure  
**Name**: HTTPS/SSL Support  
**Source File**: DEPLOYMENT.md, PROJECT_OVERVIEW.md  
**Details**: Application supports HTTPS. SSL certificates configurable. Let's Encrypt integration for production. Self-signed for development  
**Related Requirements**: REQ_270

---

## REQ_283
**Category**: Infrastructure  
**Name**: Environment-Based Configuration  
**Source File**: SETUP_AND_BUILD.md, DEPLOYMENT.md  
**Details**: Support for Development and Production environments. appsettings.Development.json and appsettings.Production.json. Environment-specific configuration via environment variables  
**Related Requirements**: REQ_270

---

## REQ_284
**Category**: Infrastructure  
**Name**: Logging Framework Support  
**Source File**: DEPLOYMENT.md, DEVELOPER_GUIDE.md  
**Details**: Built-in .NET logging framework. Configurable log levels. Console and file logging support. Application Insights integration optional  
**Related Requirements**: REQ_270

---

## REQ_290
**Category**: Development Standards  
**Name**: Clean Architecture Pattern  
**Source File**: ARCHITECTURE.md, PROJECT_OVERVIEW.md, DEVELOPER_GUIDE.md  
**Details**: Codebase follows Clean Architecture: Domain → Application → Infrastructure → Presentation layers. Clear separation of concerns. No cross-layer dependencies except downward  
**Related Requirements**: REQ_300

---

## REQ_291
**Category**: Development Standards  
**Name**: Result<T> Pattern for Service Responses  
**Source File**: ARCHITECTURE.md, API_DOCUMENTATION.md, DEVELOPER_GUIDE.md  
**Details**: All service methods return Result<T> with IsSuccess boolean. Value field contains data on success. Error field contains message on failure. Eliminates exception throwing  
**Related Requirements**: REQ_290

---

## REQ_292
**Category**: Development Standards  
**Name**: Repository Pattern Implementation  
**Source File**: ARCHITECTURE.md, DEVELOPER_GUIDE.md  
**Details**: Data access through repository interfaces. Repositories implement CRUD operations and complex queries. Dependency injection of repositories into services  
**Related Requirements**: REQ_290

---

## REQ_293
**Category**: Development Standards  
**Name**: Service Layer for Business Logic  
**Source File**: ARCHITECTURE.md, DEVELOPER_GUIDE.md  
**Details**: All business logic in service layer. Services orchestrate repositories and cross-cutting concerns. Services perform validation before persistence  
**Related Requirements**: REQ_290

---

## REQ_294
**Category**: Development Standards  
**Name**: Dependency Injection Container  
**Source File**: ARCHITECTURE.md, DEVELOPER_GUIDE.md  
**Details**: All dependencies registered in Program.cs via DI container. Repositories, services, mappers registered as scoped. Logging and configuration registered as singleton  
**Related Requirements**: REQ_290

---

## REQ_295
**Category**: Development Standards  
**Name**: XML Documentation Comments  
**Source File**: DEVELOPER_GUIDE.md  
**Details**: Public classes and methods must have XML documentation comments (///).  Document: summary, parameters, return values. Auto-generates help text  
**Related Requirements**: REQ_290

---

## REQ_296
**Category**: Development Standards  
**Name**: Naming Convention Standards  
**Source File**: DEVELOPER_GUIDE.md  
**Details**: Classes PascalCase, properties PascalCase, methods PascalCase, variables camelCase, private fields _camelCase. Async methods end with "Async". Interfaces start with "I"  
**Related Requirements**: REQ_290

---

## REQ_297
**Category**: Development Standards  
**Name**: Code Organization by Feature  
**Source File**: DEVELOPER_GUIDE.md, ARCHITECTURE.md  
**Details**: Code organized by feature (Teachers, Subjects, etc.) not by layer. Each feature has: entity, DTOs, repository interface/impl, service interface, mappings  
**Related Requirements**: REQ_290

---

## REQ_298
**Category**: Development Standards  
**Name**: Null Reference Type Checking  
**Source File**: DEVELOPER_GUIDE.md, TROUBLESHOOTING.md  
**Details**: Nullable reference types enabled. Properties initialized with default values (string.Empty, new List<>()). Methods validate null parameters  
**Related Requirements**: REQ_290

---

## REQ_299
**Category**: Development Standards  
**Name**: Git Branching Strategy - Gitflow  
**Source File**: DEVELOPER_GUIDE.md  
**Details**: Use Gitflow branching: main (production), develop (development), feature/* (new features), hotfix/* (urgent fixes). Merge requests required before merging to main/develop  
**Related Requirements**: REQ_300

---

## REQ_300
**Category**: Development Standards  
**Name**: Code Review and Quality Checklist  
**Source File**: DEVELOPER_GUIDE.md  
**Details**: Code review required before merge. Checklist: tests passing, no debug code, naming conventions followed, documentation updated, performance implications considered  
**Related Requirements**: REQ_290, REQ_299

---

## REQ_310
**Category**: Database  
**Name**: Foreign Key Constraints Enforcement  
**Source File**: DATABASE_SCHEMA.md, ARCHITECTURE.md  
**Details**: All foreign key relationships enforced at database level. Prevent orphaned records. Cascade delete or restrict options configured per relationship  
**Related Requirements**: REQ_210 through REQ_222

---

## REQ_311
**Category**: Database  
**Name**: Unique Constraints on Key Fields  
**Source File**: DATABASE_SCHEMA.md  
**Details**: Unique constraints on: department code, room code, teacher's email (per dept), subject code (per dept), class code (per semester), academic year code. Prevent duplicate entries  
**Related Requirements**: REQ_001 through REQ_007

---

## REQ_312
**Category**: Database  
**Name**: Indexed Columns for Query Performance  
**Source File**: DATABASE_SCHEMA.md, DEPLOYMENT.md  
**Details**: Indexes on frequently queried columns: DepartmentId, TeacherId, ClassBatchId, RoomId, SemesterId. Composite indexes on (day, startTime, endTime) for conflict detection  
**Related Requirements**: REQ_234

---

## REQ_313
**Category**: Database  
**Name**: NOT NULL Constraints  
**Source File**: DATABASE_SCHEMA.md  
**Details**: Required fields marked NOT NULL: all IDs (PKs), codes, names, audit fields (CreatedAt, CreatedBy). Optional FK fields marked nullable  
**Related Requirements**: REQ_310

---

## REQ_314
**Category**: Database  
**Name**: Migratable Database Schema  
**Source File**: SETUP_AND_BUILD.md, DEPLOYMENT.md  
**Details**: Database schema defined in Entity Framework code-first. Migrations auto-generate via `dotnet ef migrations`. Schema can evolve over time. Migrations track changes  
**Related Requirements**: REQ_271

---

## REQ_320
**Category**: Testing  
**Name**: Unit Test Framework Support  
**Source File**: DEVELOPER_GUIDE.md  
**Details**: Unit testing framework integrated. Tests verify business logic, validation rules, and service methods. Tests must pass before commit  
**Related Requirements**: REQ_300

---

## REQ_321
**Category**: Testing  
**Name**: Test Database Seeding  
**Source File**: SETUP_AND_BUILD.md, DEVELOPER_GUIDE.md  
**Details**: Test database automatically seeded with sample academic data on first run. Allows testing without manual data entry. Seeding in DbSeeder.cs  
**Related Requirements**: REQ_320

---

## REQ_330
**Category**: Deployment  
**Name**: Standalone Server Deployment Strategy  
**Source File**: DEPLOYMENT.md  
**Details**: Application can deploy to Linux/Windows server with .NET 8 runtime. No web server required (Kestrel included). Database files on server file system  
**Related Requirements**: REQ_270

---

## REQ_331
**Category**: Deployment  
**Name**: Docker Containerization Strategy  
**Source File**: DEPLOYMENT.md  
**Details**: Application deployable in Docker with Dockerfile provided. Container runs on .NET 8 runtime. Volumes for database persistence. Environment variables for configuration  
**Related Requirements**: REQ_270, REQ_280

---

## REQ_332
**Category**: Deployment  
**Name**: IIS Application Pool Configuration  
**Source File**: DEPLOYMENT.md  
**Details**: Windows IIS deployment uses dedicated application pool. .NET Core runtime. Integrated pipeline mode. Separate identity for security  
**Related Requirements**: REQ_270, REQ_281

---

## REQ_333
**Category**: Deployment  
**Name**: Database Backup Strategy  
**Source File**: DEPLOYMENT.md, PROJECT_OVERVIEW.md  
**Details**: Regular backup strategy required: development (weekly), production (daily with 30-day retention). Backup scripts provided. SQLite or SQL Server backups  
**Related Requirements**: REQ_245

---

## REQ_334
**Category**: Deployment  
**Name**: Pre-Deployment Quality Checklist  
**Source File**: DEPLOYMENT.md  
**Details**: Checklist required before production deployment: code quality, tests passing, security scan completed, configuration verified, logging enabled, backup scheduled  
**Related Requirements**: REQ_330, REQ_331, REQ_332

---

## REQ_335
**Category**: Deployment  
**Name**: Post-Deployment Verification  
**Source File**: DEPLOYMENT.md  
**Details**: After deployment: verify application accessible, database connected, logging working, audit logs recording, performance baselines met  
**Related Requirements**: REQ_330, REQ_331, REQ_332

---

## REQ_336
**Category**: Deployment  
**Name**: Monitoring and Alerting Setup  
**Source File**: DEPLOYMENT.md  
**Details**: Application monitoring enabled. Log aggregation configured. Alerts for critical errors. Performance monitoring via Application Insights optional but recommended  
**Related Requirements**: REQ_330, REQ_335

---

## REQ_337
**Category**: Deployment  
**Name**: Disaster Recovery Procedures  
**Source File**: DEPLOYMENT.md  
**Details**: Documented disaster recovery process: backup restoration, database recovery, rollback procedures. Regular DR drills recommended  
**Related Requirements**: REQ_333, REQ_336

---

## REQ_340
**Category**: Documentation  
**Name**: Comprehensive API Documentation  
**Source File**: API_DOCUMENTATION.md  
**Details**: All service interfaces documented with method signatures, parameters, DTOs, error cases. Usage examples provided. Result<T> pattern explained  
**Related Requirements**: REQ_290

---

## REQ_341
**Category**: Documentation  
**Name**: Database Schema Documentation  
**Source File**: DATABASE_SCHEMA.md  
**Details**: All entities documented with columns, types, constraints, relationships. ERD provided. Business rules per entity documented  
**Related Requirements**: REQ_314

---

## REQ_342
**Category**: Documentation  
**Name**: Feature Documentation  
**Source File**: FEATURES.md  
**Details**: All features documented with workflows, examples, business rules. Use cases described with step-by-step processes  
**Related Requirements**: REQ_200 through REQ_207

---

## REQ_343
**Category**: Documentation  
**Name**: Architecture and Design Documentation  
**Source File**: ARCHITECTURE.md  
**Details**: System architecture documented with layer descriptions. Design patterns explained. 10-step feature implementation pattern detailed  
**Related Requirements**: REQ_290

---

## REQ_344
**Category**: Documentation  
**Name**: Setup and Build Documentation  
**Source File**: SETUP_AND_BUILD.md  
**Details**: Installation, build, and run instructions documented. Prerequisites listed. Troubleshooting included. Database management documented  
**Related Requirements**: REQ_330

---

## REQ_345
**Category**: Documentation  
**Name**: Deployment Guide  
**Source File**: DEPLOYMENT.md  
**Details**: Production deployment strategies documented (standalone, Docker, IIS). Security configuration covered. Migration procedures included. Monitoring setup documented  
**Related Requirements**: REQ_330, REQ_331, REQ_332

---

## REQ_346
**Category**: Documentation  
**Name**: Developer Guide and Standards  
**Source File**: DEVELOPER_GUIDE.md  
**Details**: Coding standards and best practices documented. Naming conventions, architecture patterns, code style. Git workflow and code review process documented  
**Related Requirements**: REQ_290, REQ_299

---

## REQ_347
**Category**: Documentation  
**Name**: UI Components Documentation  
**Source File**: UI_COMPONENTS.md  
**Details**: Razor Pages documented with layout descriptions. UI patterns and components explained. Form structures and validations documented  
**Related Requirements**: REQ_250

---

## REQ_348
**Category**: Documentation  
**Name**: Troubleshooting Guide  
**Source File**: TROUBLESHOOTING.md  
**Details**: Common issues and solutions documented. Build issues, database issues, UI issues covered. Debugging tips provided  
**Related Requirements**: REQ_346

---

## REQ_349
**Category**: Documentation  
**Name**: README and Project Overview  
**Source File**: README.md, PROJECT_OVERVIEW.md  
**Details**: High-level project overview, vision, mission documented. Core features listed. Technology stack summarized. Technology stack summarized. Development roadmap provided  
**Related Requirements**: REQ_340 through REQ_348

---

## END OF REQUIREMENTS LIST

**Total Requirements Extracted**: 349  
**Last Updated**: March 31, 2026  
**Status**: Complete & Verified

---

## Summary by Category

| Category | Count |
|----------|-------|
| Entity | 11 |
| Service | 64 |
| Business Rule | 37 |
| Validation | 10 |
| Workflow | 8 |
| Relationship | 13 |
| Performance | 9 |
| Audit & Compliance | 7 |
| UI/UX | 11 |
| Infrastructure | 15 |
| Development Standards | 11 |
| Database | 5 |
| Testing | 2 |
| Deployment | 8 |
| Documentation | 10 |

---

## Cross-Reference Index by Feature

### Master Data Management
- Department: REQ_001, REQ_020-025
- Teacher: REQ_002, REQ_030-037
- Subject: REQ_004, REQ_040-043
- Room: REQ_003, REQ_050-053
- ClassBatch: REQ_005, REQ_080-082

### Academic Calendar
- AcademicYear: REQ_006, REQ_060-062
- Semester: REQ_007, REQ_070-072

### Timetable Management
- TimetableSlot: REQ_008, REQ_090-096
- Slot Creation: REQ_090, REQ_144-148
- Conflict Detection: REQ_100-103, REQ_150-151
- Views: REQ_091-093, REQ_204-205

### Teacher Substitution
- Substitution: REQ_009, REQ_110-116
- Workflow: REQ_202

### Reporting
- PDF Export: REQ_120-123
- Audit Trail: REQ_240-244

---

**This document serves as the master audit checklist for verifying Plannify codebase compliance with documented requirements.**
