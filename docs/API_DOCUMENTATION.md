# Plannify API Documentation

## 📚 Overview

This document provides comprehensive documentation of Plannify's service layer APIs. The API follows RESTful principles using the Result<T> pattern for consistent response handling.

**API Style**: Service-Oriented Architecture (SOA)  
**Response Pattern**: Result<T> (Success/Failure)  
**Data Format**: JSON  
**Serialization**: System.Text.Json  

---

## 🏗️ Result Pattern

All API responses follow a consistent Result<T> pattern:

```csharp
public class Result<T>
{
    public bool IsSuccess { get; set; }
    public T? Value { get; set; }
    public string? Error { get; set; }
    
    public static Result<T> Success(T value) => 
        new() { IsSuccess = true, Value = value };
    
    public static Result<T> Failure(string error) => 
        new() { IsSuccess = false, Error = error };
}
```

### Response Examples

**Success Response**:
```json
{
    "isSuccess": true,
    "value": {
        "id": 1,
        "name": "John Doe",
        "email": "john@example.com"
    },
    "error": null
}
```

**Failure Response**:
```json
{
    "isSuccess": false,
    "value": null,
    "error": "Teacher with ID 999 not found"
}
```

---

## 👨‍🏫 Teacher Service

### ITeacherService Interface

#### CreateAsync(CreateTeacherRequest request)
Creates a new teacher profile.

**Request DTO**:
```csharp
public class CreateTeacherRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public decimal HoursPerWeek { get; set; } = 0;
}
```

**Response DTO**:
```csharp
public class TeacherDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public decimal HoursPerWeek { get; set; }
    public decimal Workload { get; set; }
    public bool IsAvailable { get; set; }
    public DepartmentDto? Department { get; set; }
    public List<TimetableSlotDto> TimetableSlots { get; set; } = new();
}
```

**Validation Rules**:
- Name must not be empty
- Email must be valid format
- Department must exist
- HoursPerWeek must be >= 0

**Example Usage**:
```csharp
var request = new CreateTeacherRequest
{
    Name = "Dr. Jane Smith",
    Email = "jane.smith@university.edu",
    DepartmentId = 1,
    EmployeeId = "EMP001",
    HoursPerWeek = 14
};

var result = await _teacherService.CreateAsync(request);
if (result.IsSuccess)
{
    var teacher = result.Value;
    // Use teacher data
}
```

---

#### GetByIdAsync(int id)
Retrieves a teacher by ID.

**Returns**: `Result<TeacherDto>`

**Errors**:
- "Teacher not found if ID doesn't exist

---

#### GetAllAsync()
Retrieves all teachers paginated.

**Returns**: `Result<List<TeacherDto>>`

**Pagination**: Configurable via settings

---

#### GetByDepartmentAsync(int departmentId)
Retrieves all teachers in a department.

**Returns**: `Result<List<TeacherDto>>`

---

#### GetByAvailabilityAsync(bool isAvailable)
Retrieves teachers filtered by availability.

**Returns**: `Result<List<TeacherDto>>`

---

#### UpdateAsync(int id, UpdateTeacherRequest request)
Updates an existing teacher.

**Request DTO**:
```csharp
public class UpdateTeacherRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal HoursPerWeek { get; set; }
    public decimal Workload { get; set; }
    public bool IsAvailable { get; set; }
}
```

**Validation**:
- Email must be unique
- Hours must be >= 0
- Workload must be 0-100%

---

#### DeleteAsync(int id)
Deletes a teacher (soft delete recommended).

**Returns**: `Result<Unit>`

**Restrictions**:
- Cannot delete if active timetable slots assigned
- Cannot delete if substitution records exist

---

#### GetWorkloadSummaryAsync()
Gets workload summary for all teachers.

**Returns**: `Result<List<TeacherWorkloadSummaryDto>>`

```csharp
public class TeacherWorkloadSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal AssignedHours { get; set; }
    public decimal WorkloadPercentage { get; set; }
    public int TimetableSlotsCount { get; set; }
    public string WorkloadStatus { get; set; } = "Normal"; // Green/Orange/Red
}
```

---

## 🏢 Department Service

### IDepartmentService Interface

#### CreateAsync(CreateDepartmentRequest request)
Creates a new department.

**Request DTO**:
```csharp
public class CreateDepartmentRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
}
```

**Response DTO**:
```csharp
public class DepartmentDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int TeacherCount { get; set; }
    public int SubjectCount { get; set; }
}
```

**Validation**:
- Code must be unique
- Name must not be empty
- Name must be unique

---

#### UpdateAsync(int id, UpdateDepartmentRequest request)
Updates department details.

---

#### DeleteAsync(int id)
Deletes a department (if no references).

**Restrictions**:
- Cannot delete if teachers assigned
- Cannot delete if subjects assigned
- Cannot delete if classes assigned

---

#### GetAllAsync()
Retrieves all departments.

---

#### GetByCodeAsync(string code)
Retrieves department by code.

---

#### GetSummaryAsync()
Gets department summary with statistics.

---

## 🎓 Subject Service

### ISubjectService Interface

#### CreateAsync(CreateSubjectRequest request)
Creates a new subject.

**Request DTO**:
```csharp
public class CreateSubjectRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Credits { get; set; }
    public int DepartmentId { get; set; }
    public string SubjectType { get; set; } = "Theory"; // Theory, Lab, Practical, etc.
    public string Description { get; set; } = string.Empty;
}
```

**Response DTO**:
```csharp
public class SubjectDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Credits { get; set; }
    public int DepartmentId { get; set; }
    public string SubjectType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int TimetableSlotsCount { get; set; }
}
```

**Subject Types**:
- Theory
- Lab
- Practical
- Seminar
- Tutorial
- Project

---

#### GetByDepartmentAsync(int departmentId)
Gets subjects for a department.

---

#### GetByTypeAsync(string subjectType)
Gets subjects filtered by type.

---

## 🏫 Room Service

### IRoomService Interface

#### CreateAsync(CreateRoomRequest request)
Creates a new room.

**Request DTO**:
```csharp
public class CreateRoomRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string Location { get; set; } = string.Empty;
    public string RoomType { get; set; } = "Classroom";
    public bool IsAvailable { get; set; } = true;
}
```

**Room Types**:
- Classroom
- Lab
- Auditorium
- Seminar Hall
- Tutorial Room

---

#### CheckAvailabilityAsync(int roomId, TimeOnly startTime, TimeOnly endTime, string day)
Checks if room is available for a time slot.

**Returns**: `Result<bool>`

---

#### GetAvailableRoomsAsync(TimeOnly startTime, TimeOnly endTime, string day)
Gets all available rooms for a time slot.

---

## 📅 Timetable Slot Service

### ITimetableSlotService Interface

#### CreateAsync(CreateTimetableSlotRequest request)
Creates a new timetable slot.

**Request DTO**:
```csharp
public class CreateTimetableSlotRequest
{
    public int SemesterId { get; set; }
    public string Day { get; set; } = string.Empty;
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int? TeacherId { get; set; }
    public int? SubjectId { get; set; }
    public int ClassBatchId { get; set; }
    public int? RoomId { get; set; }
    public string SlotType { get; set; } = "Theory";
    public bool IsLabSession { get; set; } = false;
    public string? LabGroupTag { get; set; }
}
```

**Validation**:
- Day must be valid (Mon-Sun)
- End time > Start time
- Duration >= 30 minutes
- No teacher/room/class conflicts
- Semester must exist
- ClassBatch must exist

---

#### GetByClassAsync(int classBatchId, int? semesterId = null)
Gets all timetable slots for a class.

**Returns**: `Result<List<TimetableSlotDto>>`

---

#### GetByTeacherAsync(int teacherId, int? semesterId = null)
Gets all timetable slots for a teacher.

---

#### GetByRoomAsync(int roomId, int? semesterId = null)
Gets all timetable slots for a room.

---

#### DetectConflictsAsync(int semesterId)
Detects all conflicts in a semester's timetable.

---

## 🔄 Conflict Detector Service

### IConflictDetectorService Interface

#### HasTeacherConflictAsync(int teacherId, TimeOnly startTime, TimeOnly endTime, string day, int? excludeSlotId = null)
Checks if teacher has a time conflict.

**Returns**: `Result<bool>`

**Use Case**: Prevent teacher double-booking

**Logic**:
```
IF teacher has any timetable slot on same day with overlapping times
AND slot ID is not in exclude list
THEN conflict = true
```

---

#### HasRoomConflictAsync(int roomId, TimeOnly startTime, TimeOnly endTime, string day, int? excludeSlotId = null)
Checks if room has a time conflict.

**Returns**: `Result<bool>`

**Use Case**: Prevent room overbooking

---

#### HasClassConflictAsync(int classBatchId, TimeOnly startTime, TimeOnly endTime, string day, int? excludeSlotId = null)
Checks if class has a time conflict.

**Returns**: `Result<bool>`

**Use Case**: Prevent class double-booking

---

#### GetAllConflictsAsync(int semesterId)
Gets all conflicts in a semester.

**Returns**: `Result<ConflictSummaryDto>`

```csharp
public class ConflictSummaryDto
{
    public List<TeacherConflictDto> TeacherConflicts { get; set; }
    public List<RoomConflictDto> RoomConflicts { get; set; }
    public List<ClassConflictDto> ClassConflicts { get; set; }
    public int TotalConflicts { get; set; }
    public DateTime DetectedAt { get; set; }
}
```

---

## 🔄 Substitution Service

### ISubstitutionService Interface

#### CreateAsync(CreateSubstitutionRequest request)
Creates a teacher substitution.

**Request DTO**:
```csharp
public class CreateSubstitutionRequest
{
    public int TimetableSlotId { get; set; }
    public int OriginalTeacherId { get; set; }
    public int SubstituteTeacherId { get; set; }
    public DateTime DateFrom { get; set; }
    public DateTime DateTo { get; set; }
    public string Reason { get; set; } = string.Empty;
}
```

**Response DTO**:
```csharp
public class SubstitutionDto
{
    public int Id { get; set; }
    public int TimetableSlotId { get; set; }
    public int OriginalTeacherId { get; set; }
    public int SubstituteTeacherId { get; set; }
    public DateTime DateFrom { get; set; }
    public DateTime DateTo { get; set; }
    public string Reason { get; set; } = string.Empty;
    public bool IsUrgent { get; set; }
    public bool IsResolved { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

**Urgency Calculation**:
- IsUrgent = true if DateFrom is < 24 hours from now

---

#### GetByTeacherAsync(int teacherId, bool onlyActive = true)
Gets substitutions for a teacher.

---

#### GetUrgentAsync()
Gets all urgent substitutions (< 24hrs notice).

---

#### ResolveAsync(int substitutionId)
Marks substitution as resolved.

---

#### GetAvailableSubstitutesAsync(int timetableSlotId, DateTime date)
Gets available substitute teachers for a slot.

**Logic**:
```
FOR each teacher in system
  IF teacher can teach the subject of the slot
  AND teacher has no timetable conflict on that date/time
  AND teacher is available (IsAvailable = true)
  THEN add to available list
```

---

## 🏷️ Academic Year Service

### IAcademicYearService Interface

#### CreateAsync(CreateAcademicYearRequest request)
Creates an academic year.

---

#### ActivateAsync(int id)
Activates an academic year (deactivates others).

---

#### GetActiveAsync()
Gets currently active academic year.

---

#### GetSemestersAsync(int academicYearId)
Gets all semesters in an academic year.

---

## 📊 Semester Service

### ISemesterService Interface

#### CreateAsync(CreateSemesterRequest request)
Creates a semester.

---

#### ActivateAsync(int id)
Activates a semester (deactivates others in same year).

---

#### GetActiveAsync()
Gets currently active semester.

---

## 🎓 Class Batch Service

### IClassBatchService Interface

#### CreateAsync(CreateClassBatchRequest request)
Creates a class batch.

---

#### GetBySemesterAsync(int semesterId)
Gets all classes in a semester.

---

## 📝 Audit Service

### AuditService

#### LogAsync(string operation, string entityType, int entityId, string details, string? userId = null)
Logs an operation to audit trail.

**Operations**:
- CREATE
- UPDATE
- DELETE
- EXPORT
- PRINT
- RESOLVE

---

## 🛠️ Service Registration (Program.cs)

```csharp
// Repositories
builder.Services.AddScoped<ITeacherRepository, TeacherRepository>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<ISemesterRepository, SemesterRepository>();
builder.Services.AddScoped<IClassBatchRepository, ClassBatchRepository>();
builder.Services.AddScoped<IAcademicYearRepository, AcademicYearRepository>();
builder.Services.AddScoped<ITimetableSlotRepository, TimetableSlotRepository>();
builder.Services.AddScoped<ISubstitutionRepository, SubstitutionRepository>();

// Services
builder.Services.AddScoped<ITeacherService, TeacherService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<ISemesterService, SemesterService>();
builder.Services.AddScoped<IClassBatchService, ClassBatchService>();
builder.Services.AddScoped<IAcademicYearService, AcademicYearService>();
builder.Services.AddScoped<ITimetableSlotService, TimetableSlotService>();
builder.Services.AddScoped<ISubstitutionService, SubstitutionService>();

// Infrastructure Services
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<IConflictDetectorService, ConflictDetector>();

// AutoMapper
builder.Services.AddAutoMapper(
    typeof(TeacherMappingProfile),
    typeof(DepartmentMappingProfile),
    typeof(RoomMappingProfile),
    typeof(SubjectMappingProfile),
    typeof(SemesterMappingProfile),
    typeof(ClassBatchMappingProfile),
    typeof(AcademicYearMappingProfile),
    typeof(TimetableSlotMappingProfile),
    typeof(SubstitutionMappingProfile)
);
```

---

## 🔐 Error Handling

All services use consistent error handling:

```csharp
try
{
    // Operation
    var result = await operation();
    return Result<T>.Success(result);
}
catch (DomainException ex)
{
    return Result<T>.Failure(ex.Message);
}
catch (Exception ex)
{
    return Result<T>.Failure($"An error occurred: {ex.Message}");
}
```

---

## 📖 Common Error Messages

| Error | Meaning | Solution |
|-------|---------|----------|
| "Teacher not found" | Invalid teacher ID | Verify ID exists |
| "Department not found" | Invalid department ID | Create department first |
| "Teacher has scheduling conflict" | Proposed slot conflicts | Choose different time |
| "Room is not available" | Room already booked | Select different room |
| "Class has conflict" | Class already scheduled | Adjust timing |
| "Invalid day of week" | Day not Mon-Sun | Use valid weekday |
| "Duration less than 30 minutes" | Slot too short | Extend duration |

---

**Last Updated**: March 30, 2026  
**Version**: 1.0.0  
**API Format**: Service-Oriented with Result<T> Pattern
