# Plannify Database Schema Documentation

## 📊 Database Overview

Plannify uses **SQLite** as its primary database, providing lightweight, file-based storage suitable for educational institutions of various sizes. The database follows relational design principles with comprehensive foreign key constraints.

**Database File**: `timegrid.db`  
**ORM**: Entity Framework Core 8.0  
**Connection**: SQLite provider

---

## 🗂️ Entity Relationship Diagram (ERD)

```
┌──────────────────┐         ┌──────────────────┐
│   Department     │◄───┬────│     Teacher      │
├──────────────────┤    │    ├──────────────────┤
│ Id (PK)          │    │    │ Id (PK)          │
│ Code             │    │    │ Name             │
│ Name             │    │    │ Email            │
│ Description      │    │    │ EmployeeId       │
│ Location         │    │    │ DepartmentId (FK)│
└──────────────────┘    │    │ HoursPerWeek     │
                        │    │ Workload %       │
┌──────────────────┐    │    └──────────────────┘
│ AcademicYear     │    │
├──────────────────┤    │    ┌──────────────────┐
│ Id (PK)          │    │    │     Room         │
│ Code             │    │    ├──────────────────┤
│ Year             │    │    │ Id (PK)          │
│ StartDate        │    │    │ Code             │
│ EndDate          │    │    │ Name             │
│ IsActive         │    │    │ Capacity         │
└──────┬───────────┘    │    │ Location         │
       │                │    │ IsAvailable      │
       │                │    └──────────────────┘
       ↓                │
┌──────────────────┐    │    ┌──────────────────┐
│   Semester       │    │    │    Subject       │
├──────────────────┤    │    ├──────────────────┤
│ Id (PK)          │    │    │ Id (PK)          │
│ Code             │    │    │ Code             │
│ Name             │    │    │ Name             │
│ StartDate        │    │    │ Credits          │
│ EndDate          │    │    │ DepartmentId(FK) │
│ AcademicYearId   │    │    │ SubjectType      │
│ IsActive         │    │    └──────────────────┘
└──────┬───────────┘    │
       │                │    ┌──────────────────┐
       │                ├────│   ClassBatch     │
       │                │    ├──────────────────┤
       │                │    │ Id (PK)          │
       │                │    │ Code             │
       │                │    │ Name             │
       │                │    │ Capacity         │
       │                │    │ DepartmentId(FK) │
       │                │    │ SemesterId (FK)  │
       │                │    └──────────────────┘
       │                │
       └────┬───────────┘
            │
            ↓
┌──────────────────────────┐
│   TimetableSlot          │
├──────────────────────────┤
│ Id (PK)                  │
│ SemesterId (FK)          │
│ Day                      │
│ StartTime                │
│ EndTime                  │
│ TeacherId (FK) - Null    │
│ SubjectId (FK) - Null    │
│ ClassBatchId (FK)        │
│ RoomId (FK) - Null       │
│ SlotType                 │
│ IsLabSession             │
│ LabGroupTag              │
│ CreatedAt                │
│ CreatedBy                │
│ LastModifiedAt           │
│ LastModifiedBy           │
└──────────────────────────┘

┌──────────────────────────┐
│    Substitution          │
├──────────────────────────┤
│ Id (PK)                  │
│ TimetableSlotId (FK)     │
│ OriginalTeacherId (FK)   │
│ SubstituteTeacherId (FK) │
│ DateFrom                 │
│ DateTo                   │
│ Reason                   │
│ CreatedAt                │
│ CreatedBy                │
│ IsResolved               │
└──────────────────────────┘

┌──────────────────────────┐
│      AuditLog            │
├──────────────────────────┤
│ Id (PK)                  │
│ Operation                │
│ EntityType               │
│ EntityId                 │
│ Details                  │
│ Timestamp                │
│ UserId                   │
└──────────────────────────┘
```

---

## 📋 Entity Specifications

### 1. Department

**Purpose**: Represents academic departments within the institution

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | INT | PK, AutoIncrement | Unique identifier |
| Code | VARCHAR(50) | UNIQUE, NOT NULL | Department code (e.g., "CSE") |
| Name | VARCHAR(200) | NOT NULL | Department full name |
| Description | TEXT | NULL | Detailed description |
| Location | VARCHAR(500) | NULL | Physical location |
| CreatedAt | DATETIME | NOT NULL | Creation timestamp |
| CreatedBy | VARCHAR(200) | NOT NULL | User who created |
| LastModifiedAt | DATETIME | NULL | Last modification timestamp |
| LastModifiedBy | VARCHAR(200) | NULL | User who last modified |

**Relationships**:
- One-to-Many with Teacher
- One-to-Many with Subject
- One-to-Many with ClassBatch

**Indexes**:
- Code (UNIQUE)
- Name

---

### 2. Teacher

**Purpose**: Manages faculty members and their workload

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | INT | PK, AutoIncrement | Unique identifier |
| Name | VARCHAR(200) | NOT NULL | Teacher full name |
| Email | VARCHAR(200) | NOT NULL | Email address |
| EmployeeId | VARCHAR(50) | UNIQUE, NULL | Official employee ID |
| DepartmentId | INT | FK, NOT NULL | References Department |
| HoursPerWeek | DECIMAL(5,2) | NOT NULL | Teaching hours per week |
| Workload | DECIMAL(5,2) | NOT NULL | Workload percentage (0-100) |
| IsAvailable | BOOLEAN | NOT NULL | Availability status |
| CreatedAt | DATETIME | NOT NULL | Creation timestamp |
| CreatedBy | VARCHAR(200) | NOT NULL | User who created |
| LastModifiedAt | DATETIME | NULL | Last modification timestamp |
| LastModifiedBy | VARCHAR(200) | NULL | User who last modified |

**Relationships**:
- Many-to-One with Department
- One-to-Many with TimetableSlot (as teacher)
- One-to-Many with Substitution (as original teacher)
- One-to-Many with Substitution (as substitute teacher)

**Indexes**:
- DepartmentId
- Email
- EmployeeId

**Business Rules**:
- Workload must be 0-100%
- Email must be unique per department
- Cannot delete if assigned to active timetable slots

---

### 3. Room

**Purpose**: Physical spaces available for classes

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | INT | PK, AutoIncrement | Unique identifier |
| Code | VARCHAR(50) | UNIQUE, NOT NULL | Room code (e.g., "A101") |
| Name | VARCHAR(200) | NOT NULL | Room name/description |
| Capacity | INT | NOT NULL | Student capacity |
| Location | VARCHAR(500) | NULL | Building/location |
| RoomType | VARCHAR(50) | NOT NULL | Lab, Classroom, Auditorium, etc. |
| IsAvailable | BOOLEAN | NOT NULL | Availability status |
| CreatedAt | DATETIME | NOT NULL | Creation timestamp |
| CreatedBy | VARCHAR(200) | NOT NULL | User who created |
| LastModifiedAt | DATETIME | NULL | Last modification timestamp |
| LastModifiedBy | VARCHAR(200) | NULL | User who last modified |

**Relationships**:
- One-to-Many with TimetableSlot

**Indexes**:
- Code (UNIQUE)
- Location
- RoomType

**Business Rules**:
- Capacity must be positive
- Cannot assign to conflicting time slots
- Cannot be double-booked

---

### 4. Subject

**Purpose**: Academic courses and subjects offered

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | INT | PK, AutoIncrement | Unique identifier |
| Code | VARCHAR(50) | NOT NULL | Subject code (e.g., "CS101") |
| Name | VARCHAR(200) | NOT NULL | Subject name |
| Credits | DECIMAL(3,1) | NOT NULL | Credit hours |
| DepartmentId | INT | FK, NOT NULL | References Department |
| SubjectType | VARCHAR(50) | NOT NULL | Theory, Lab, Practical, etc. |
| Description | TEXT | NULL | Subject description |
| CreatedAt | DATETIME | NOT NULL | Creation timestamp |
| CreatedBy | VARCHAR(200) | NOT NULL | User who created |
| LastModifiedAt | DATETIME | NULL | Last modification timestamp |
| LastModifiedBy | VARCHAR(200) | NULL | User who last modified |

**Relationships**:
- Many-to-One with Department
- One-to-Many with TimetableSlot

**Indexes**:
- Code (composite with DepartmentId)
- DepartmentId
- SubjectType

**Business Rules**:
- Code must be unique per department
- Credits must be positive
- Subject type must be predefined

---

### 5. AcademicYear

**Purpose**: Academic year definition and management

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | INT | PK, AutoIncrement | Unique identifier |
| Code | VARCHAR(50) | UNIQUE, NOT NULL | Year code (e.g., "2024-25") |
| Year | VARCHAR(20) | NOT NULL | Year representation |
| StartDate | DATE | NOT NULL | Academic year start |
| EndDate | DATE | NOT NULL | Academic year end |
| IsActive | BOOLEAN | NOT NULL | Active status flag |
| CreatedAt | DATETIME | NOT NULL | Creation timestamp |
| CreatedBy | VARCHAR(200) | NOT NULL | User who created |
| LastModifiedAt | DATETIME | NULL | Last modification timestamp |
| LastModifiedBy | VARCHAR(200) | NULL | User who last modified |

**Relationships**:
- One-to-Many with Semester

**Indexes**:
- Code (UNIQUE)
- IsActive
- StartDate

**Business Rules**:
- Only one year can be active at a time
- End date must be after start date
- Cannot have overlapping years
- Cannot delete if semesters are assigned
- Admin manages all academic years

---

### 6. Semester

**Purpose**: Semesters within an academic year

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | INT | PK, AutoIncrement | Unique identifier |
| Code | VARCHAR(50) | NOT NULL | Semester code (e.g., "SEM1") |
| Name | VARCHAR(200) | NOT NULL | Semester name |
| StartDate | DATE | NOT NULL | Semester start date |
| EndDate | DATE | NOT NULL | Semester end date |
| AcademicYearId | INT | FK, NOT NULL | References AcademicYear |
| IsActive | BOOLEAN | NOT NULL | Active status flag |
| CreatedAt | DATETIME | NOT NULL | Creation timestamp |
| CreatedBy | VARCHAR(200) | NOT NULL | User who created |
| LastModifiedAt | DATETIME | NULL | Last modification timestamp |
| LastModifiedBy | VARCHAR(200) | NULL | User who last modified |

**Relationships**:
- Many-to-One with AcademicYear
- One-to-Many with ClassBatch
- One-to-Many with TimetableSlot

**Indexes**:
- AcademicYearId
- IsActive
- Code (composite with AcademicYearId)

**Business Rules**:
- Only one semester per academic year can be active
- End date must be after start date
- Dates must be within academic year bounds
- Cannot delete if classes/slots assigned

---

### 7. ClassBatch

**Purpose**: Student class groups for timetabling

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | INT | PK, AutoIncrement | Unique identifier |
| Code | VARCHAR(50) | NOT NULL | Class code (e.g., "CSE-A-3") |
| Name | VARCHAR(200) | NOT NULL | Class name |
| Capacity | INT | NOT NULL | Number of students |
| DepartmentId | INT | FK, NOT NULL | References Department |
| SemesterId | INT | FK, NOT NULL | References Semester |
| CreatedAt | DATETIME | NOT NULL | Creation timestamp |
| CreatedBy | VARCHAR(200) | NOT NULL | User who created |
| LastModifiedAt | DATETIME | NULL | Last modification timestamp |
| LastModifiedBy | VARCHAR(200) | NULL | User who last modified |

**Relationships**:
- Many-to-One with Department
- Many-to-One with Semester
- One-to-Many with TimetableSlot

**Indexes**:
- Code (composite with SemesterId)
- DepartmentId
- SemesterId

**Business Rules**:
- Code must be unique per semester
- Capacity must be positive
- Cannot be deleted if timetable slots exist

---

### 8. TimetableSlot

**Purpose**: Individual time slots in the timetable

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | INT | PK, AutoIncrement | Unique identifier |
| SemesterId | INT | FK, NOT NULL | References Semester |
| Day | VARCHAR(10) | NOT NULL | Day of week (Mon-Sun) |
| StartTime | TIME | NOT NULL | Slot start time |
| EndTime | TIME | NOT NULL | Slot end time |
| TeacherId | INT | FK, NULL | References Teacher (nullable) |
| SubjectId | INT | FK, NULL | References Subject (nullable) |
| ClassBatchId | INT | FK, NOT NULL | References ClassBatch |
| RoomId | INT | FK, NULL | References Room (nullable) |
| SlotType | VARCHAR(50) | NOT NULL | Theory/Lab/Practical/Seminar/Tutorial/Project |
| IsLabSession | BOOLEAN | NOT NULL | Lab session indicator |
| LabGroupTag | VARCHAR(100) | NULL | Lab grouping tag |
| CreatedAt | DATETIME | NOT NULL | Creation timestamp |
| CreatedBy | VARCHAR(200) | NOT NULL | User who created |
| LastModifiedAt | DATETIME | NULL | Last modification timestamp |
| LastModifiedBy | VARCHAR(200) | NULL | User who last modified |

**Relationships**:
- Many-to-One with Semester
- Many-to-One with Teacher (optional)
- Many-to-One with Subject (optional)
- Many-to-One with ClassBatch
- Many-to-One with Room (optional)
- One-to-Many with Substitution

**Indexes**:
- SemesterId
- Day
- TeacherId
- ClassBatchId
- RoomId
- (StartTime, EndTime) - for conflict detection

**Business Rules**:
- Day must be valid weekday
- End time must be after start time
- Minimum duration: 30 minutes
- Cannot have teacher/room/class conflicts
- Slot type must be predefined
- At least one resource (teacher/room/subject) must be assigned

---

### 9. Substitution

**Purpose**: Track teacher substitutions for leaves/unavailability

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | INT | PK, AutoIncrement | Unique identifier |
| TimetableSlotId | INT | FK, NOT NULL | References TimetableSlot |
| OriginalTeacherId | INT | FK, NOT NULL | References Teacher |
| SubstituteTeacherId | INT | FK, NOT NULL | References Teacher |
| DateFrom | DATE | NOT NULL | Substitution start date |
| DateTo | DATE | NOT NULL | Substitution end date |
| Reason | VARCHAR(500) | NULL | Substitution reason |
| IsUrgent | BOOLEAN | NOT NULL | Urgency flag (< 24hrs) |
| CreatedAt | DATETIME | NOT NULL | Creation timestamp |
| CreatedBy | VARCHAR(200) | NOT NULL | User who created |
| IsResolved | BOOLEAN | NOT NULL | Resolution status |
| ResolvedAt | DATETIME | NULL | Resolution timestamp |
| ResolvedBy | VARCHAR(200) | NULL | User who resolved |

**Relationships**:
- Many-to-One with TimetableSlot
- Many-to-One with Teacher (original)
- Many-to-One with Teacher (substitute)

**Indexes**:
- TimetableSlotId
- OriginalTeacherId
- SubstituteTeacherId
- DateFrom
- IsUrgent

**Business Rules**:
- End date must be >= start date
- Original and substitute teachers must be different
- Substitute must be available during period
- Cannot substitute same teacher twice
- IsUrgent auto-calculated (CreatedAt to DateFrom < 24hrs)

---

### 10. AuditLog

**Purpose**: Comprehensive audit trail for compliance and debugging

| Column | Type | Constraints | Description |
|--------|------|-------------|-------------|
| Id | INT | PK, AutoIncrement | Unique identifier |
| Operation | VARCHAR(50) | NOT NULL | CREATE/UPDATE/DELETE/EXPORT |
| EntityType | VARCHAR(100) | NOT NULL | Entity name (Teacher, Subject, etc.) |
| EntityId | INT | NULL | ID of affected entity |
| Details | TEXT | NOT NULL | Operation details (JSON or text) |
| Timestamp | DATETIME | NOT NULL | Operation timestamp |
| UserId | VARCHAR(200) | NOT NULL | User who performed operation |
| IpAddress | VARCHAR(50) | NULL | Client IP address |
| UserAgent | VARCHAR(500) | NULL | Client browser/app info |

**Indexes**:
- Timestamp
- EntityType
- UserId
- Operation

**Business Rules**:
- All CUD operations must be logged
- Retention: Keep for minimum 2 years
- Cannot be modified or deleted
- Include user attribution for accountability

---

## 🔄 Database Relationships Summary

| Entity | Relationship | Cardinality | Cascade |
|--------|--------------|-------------|---------|
| Department → Teacher | One-to-Many | 1:N | Restrict |
| Department → Subject | One-to-Many | 1:N | Restrict |
| Department → ClassBatch | One-to-Many | 1:N | Restrict |
| AcademicYear → Semester | One-to-Many | 1:N | Restrict |
| Semester → ClassBatch | One-to-Many | 1:N | Restrict |
| Semester → TimetableSlot | One-to-Many | 1:N | Restrict |
| Teacher → TimetableSlot | One-to-Many | 1:N | Restrict |
| Subject → TimetableSlot | One-to-Many | 1:N | Restrict |
| ClassBatch → TimetableSlot | One-to-Many | 1:N | Restrict |
| Room → TimetableSlot | One-to-Many | 1:N | Restrict |
| TimetableSlot → Substitution | One-to-Many | 1:N | Cascade |
| Teacher → Substitution (original) | One-to-Many | 1:N | Restrict |
| Teacher → Substitution (sub) | One-to-Many | 1:N | Restrict |

**Note**: Cascade is used sparingly to prevent accidental data loss. Most relationships use Restrict to enforce data integrity.

---

## 🗄️ Database Initialization

### Schema Creation
EF Core creates the schema automatically using:
```csharp
dbContext.Database.EnsureCreated();
```

### Initial Data Seeding
The `DbSeeder` class provides:
- Default admin role creation
- Sample departments, teachers, and subjects
- Academic year and semester setup
- Sample timetable slots

---

## 📈 Performance Optimization

### Indexes
```sql
-- Composite indexes for common queries
CREATE INDEX idx_timetableslot_semester_day 
    ON TimetableSlots(SemesterId, Day);

CREATE INDEX idx_timetableslot_teacher_time 
    ON TimetableSlots(TeacherId, StartTime, EndTime);

CREATE INDEX idx_timetableslot_room_time 
    ON TimetableSlots(RoomId, StartTime, EndTime);

CREATE INDEX idx_substitution_dates 
    ON Substitutions(DateFrom, DateTo);
```

### Query Optimization
- Use projections to avoid loading unnecessary columns
- Implement pagination for large result sets
- Use eager loading (.Include()) when appropriate
- Avoid N+1 query problems

---

## 🔐 Data Integrity

### Foreign Key Constraints
All foreign keys are enforced at the database level with appropriate cascade/restrict behaviors.

### Unique Constraints
- Department.Code
- Room.Code
- Subject.Code (per department)
- ClassBatch.Code (per semester)
- Teacher.Email (per department)
- AcademicYear.Code

### Temporal Constraints
- Semester dates must be within Academic Year dates
- End dates must be >= start dates
- TimetableSlot end times must be > start times

---

## 📊 Capacity Planning

### Storage Estimates
- Typical institution (500 teachers, 10,000 students): 50-100 MB
- Large institution (5,000 teachers, 100,000 students): 500 MB - 1 GB
- Audit logs (5 years retention): 100-500 MB depending on activity

### Query Performance
- Most queries execute in < 100ms
- Complex conflict detection: < 500ms
- Timetable generation: < 2 seconds

---

**Last Updated**: March 30, 2026  
**Version**: 1.0.0  
**Database Size**: ~5-10 MB (sample data)  
**Status**: Production Ready
