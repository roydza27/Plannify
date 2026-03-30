# Plannify Features Documentation

## 📋 Complete Feature Specifications

This document provides comprehensive documentation of all Plannify features, use cases, and business workflows.

---

## 🎯 Feature Categories

1. [Master Data Management](#master-data-management)
2. [Academic Calendar Management](#academic-calendar-management)
3. [Timetable Management](#timetable-management)
4. [Conflict Detection & Resolution](#conflict-detection--resolution)
5. [Substitution Management](#substitution-management)
6. [Reporting & Export](#reporting--export)
7. [Dashboard & Analytics](#dashboard--analytics)

---

## 📚 Master Data Management

### 1.1 Department Management

**Purpose**: Organize academic structure by departments

**Features**:
- Create, read, update, delete departments
- Set department code (unique identifier)
- Track department location
- View associated teachers, subjects, and classes

**User Access**: SuperAdmin only

**Business Rules**:
- Department code must be unique
- Cannot delete if teachers/subjects/classes assigned
- Department code immutable after creation

**Workflow**:
```
SuperAdmin → Creates Department
  ├─ Enter code (e.g., "CSE")
  ├─ Enter name (e.g., "Computer Science")
  ├─ Enter description
  ├─ Enter location/building
  └─ System validates and saves
     └─ Audit logged
```

**Example Data**:
| Code | Name | Location |
|------|------|----------|
| CSE | Computer Science | Block A, 2nd Floor |
| MECH | Mechanical Engineering | Block B, Ground Floor |
| CIVIL | Civil Engineering | Block C, 1st Floor |

---

### 1.2 Teacher Management

**Purpose**: Manage faculty members and track workload

**Features**:
- Create, read, update, delete teachers
- Track workload percentage
- Assign to departments
- Link to ApplicationUser for system access
- Color-coded workload status

**User Access**: SuperAdmin (create/edit/delete), Admin/HOD (view)

**Workload Status Colors**:
- 🟢 **Green**: 0-70% (Normal)
- 🟠 **Orange**: 71-90% (Heavy)
- 🔴 **Red**: 91-100% (Overloaded)

**Workload Calculation**:
```
Workload % = (Assigned Hours per Week / Hours Per Week) × 100
```

**Workflow**:
```
SuperAdmin → Add Teacher
  ├─ Enter name and email
  ├─ Select department
  ├─ Enter employee ID
  ├─ Set hours per week
  ├─ System calculates workload
  └─ Optional: Link to ApplicationUser
     └─ Teacher can login to system
```

**Business Rules**:
- Email must be unique per department
- Cannot delete if assigned to active slots
- Workload auto-updated when slots assigned
- Cannot change email if marked unavailable

---

### 1.3 Room Management

**Purpose**: Manage physical spaces and their allocation

**Features**:
- Create, read, update, delete rooms
- Track capacity and location
- Specify room type (Lab, Classroom, Auditorium, etc.)
- Check availability for time slots
- AJAX endpoint for real-time availability checking

**User Access**: SuperAdmin (create/edit/delete), Admin/HOD (view)

**Room Types**:
- Classroom - Standard teaching space
- Lab - Computer/Science lab
- Auditorium - Large lecture hall
- Seminar Hall - Small group discussions
- Tutorial Room - One-on-one meetings

**Workflow**:
```
SuperAdmin → Add Room
  ├─ Enter code (e.g., "A101")
  ├─ Enter name
  ├─ Specify capacity
  ├─ Select room type
  ├─ Enter location/building
  └─ System saves and indexes
```

**AJAX Availability Check**:
```javascript
// Client-side: Check room availability
fetch('/api/rooms/check-availability', {
    method: 'POST',
    body: JSON.stringify({
        roomId: 5,
        day: 'Monday',
        startTime: '10:00',
        endTime: '11:00'
    })
})
.then(r => r.json())
.then(data => {
    if (data.isAvailable) {
        console.log('Room available');
    }
});
```

**Business Rules**:
- Capacity must be positive
- Room code must be unique
- Cannot assign multiple classes simultaneously
- Cannot delete if active slots assigned

---

### 1.4 Subject Management

**Purpose**: Manage academic subjects/courses

**Features**:
- Create, read, update, delete subjects
- Categorize by type (Theory, Lab, Practical, etc.)
- Assign to departments
- Track credit hours
- Multi-filter support (Department, Type, Semester)

**User Access**: SuperAdmin (create/edit/delete), All authenticated (view)

**Subject Types**:
- Theory - Lecture-based
- Lab - Hands-on practical
- Practical - Applied learning
- Seminar - Group discussion
- Tutorial - Guided problem-solving
- Project - Independent/group project work

**Workflow**:
```
SuperAdmin → Add Subject
  ├─ Enter code (e.g., "CS301")
  ├─ Enter name
  ├─ Specify credits (e.g., 3.0)
  ├─ Select department
  ├─ Select subject type
  ├─ Enter description
  └─ System saves
     └─ Available for timetable creation
```

**Multi-Filter Query**:
```
Display subjects filtered by:
├─ Department = Computer Science
├─ Type = Lab
└─ Available in = Semester 1, 2024-25
```

**Business Rules**:
- Code must be unique per department
- Credits must be positive
- Subject type predefined list only
- Cannot delete if active slots assigned

---

### 1.5 Class Batch Management

**Purpose**: Manage student class groups for scheduling

**Features**:
- Create, read, update, delete class batches
- Link to departments and semesters
- Track student capacity
- Generate timetables by class
- Link to student enrollment

**User Access**: SuperAdmin (create/edit/delete), Admin (view)

**Workflow**:
```
SuperAdmin → Add Class Batch
  ├─ Enter code (e.g., "CSE-A-3B")
  ├─ Enter name (e.g., "3rd Year CSE-A Batch")
  ├─ Set capacity (number of students)
  ├─ Select department
  ├─ Select semester
  └─ System saves
     └─ Ready for timetable assignment
```

**Code Format**:
```
{Department}{Shift}{Year}{Batch}
CSE      -    A     -   3    B
```

**Business Rules**:
- Code must be unique per semester
- Capacity must match enrollment
- Cannot delete if slots assigned
- Must belong to single department

---

## 📅 Academic Calendar Management

### 2.1 Academic Year Management

**Purpose**: Define academic years and periods

**Features**:
- Create academic years with date range
- Set active academic year (only one active)
- Auto-deactivate previous years
- Associate semesters

**User Access**: SuperAdmin only

**Workflow**:
```
SuperAdmin → Create Academic Year
  ├─ Enter code (e.g., "2024-25")
  ├─ Set start date (e.g., Aug 1, 2024)
  ├─ Set end date (e.g., Jul 31, 2025)
  ├─ System validates date range
  ├─ Save year
  └─ SuperAdmin activates year
     └─ Previous year auto-deactivated
        └─ System updates active semester filter
```

**Date Validation Rules**:
- Start date < End date
- Years cannot overlap
- End date - Start date >= 365 days

**Example Timeline**:
```
2023-24: Aug 2023 - Jul 2024
2024-25: Aug 2024 - Jul 2025 (ACTIVE)
2025-26: Aug 2025 - Jul 2026
```

---

### 2.2 Semester Management

**Purpose**: Define semesters within academic years

**Features**:
- Create semesters with date range
- Set active semester (one per year)
- Link to academic year
- Associate classes and subjects

**User Access**: SuperAdmin only

**Typical Structure**:
```
Academic Year 2024-25
├─ Semester 1: Aug 2024 - Dec 2024
└─ Semester 2: Jan 2025 - May 2025
```

**Workflow**:
```
SuperAdmin → Create Semester
  ├─ Enter code (e.g., "SEM1")
  ├─ Enter name (e.g., "Semester 1 - Winter 2024")
  ├─ Set start date (Aug 1, 2024)
  ├─ Set end date (Dec 31, 2024)
  ├─ Select academic year
  ├─ System validates within year bounds
  └─ SuperAdmin activates semester
     └─ Previous semester auto-deactivated
        └─ Timetables refiltered
```

**Constraints**:
- Semester dates must be within academic year
- One active semester per academic year
- No overlapping semesters

---

## 📊 Timetable Management

### 3.1 Timetable Slot Creation

**Purpose**: Create and manage individual class slots

**Features**:
- Define time slots with day/time
- Assign resources (teacher, subject, room, class)
- Support multiple slot types
- Lab session grouping
- Real-time conflict detection

**User Access**: Admin, HOD (create), All authenticated (view)

**Slot Structure**:
```
TimetableSlot {
  SemesterId: int,
  Day: string (Mon-Sun),
  StartTime: TimeOnly,
  EndTime: TimeOnly,
  SlotType: string (Theory/Lab/etc),
  TeacherId?: int,
  SubjectId?: int,
  ClassBatchId: int,
  RoomId?: int,
  LabGroupTag?: string
}
```

**Workflow**:
```
Admin → Create Timetable Slot
  ├─ Select semester
  ├─ Choose day of week
  ├─ Set start & end time
  ├─ Select slot type
  ├─ Assign resources:
  │  ├─ Select teacher (optional)
  │  ├─ Select subject (optional)
  │  ├─ Select class (required)
  │  └─ Select room (optional)
  ├─ (If Lab) Enter group tag
  ├─ System checks conflicts:
  │  ├─ Teacher availability
  │  ├─ Room availability
  │  └─ Class availability
  ├─ CONFLICT FOUND → Show details → Allow retry
  └─ NO CONFLICT → Save & audit log
```

**Lab Session Grouping**:
```
Lab for "CS301 - Database Lab"
├─ Group 1 (Mon 10-12): Students A-L
├─ Group 2 (Tue 10-12): Students M-Z
└─ Group 3 (Wed 10-12): Make-up session
```

**Slot Type Impact**:
- **Theory**: Standard classroom instruction
- **Lab**: Requires lab room, longer duration common
- **Practical**: Hands-on, may require special room
- **Seminar**: Discussion-based, smaller rooms
- **Tutorial**: One-on-one or small group
- **Project**: May be online/self-paced

---

### 3.2 Timetable Views

#### By Class View

**Purpose**: View complete timetable for a class

**Display**:
```
Class: 3rd Year CSE-A

┌─────────┬──────────┬──────────┬──────────┬──────────┬──────────┐
│ Time    │ Mon      │ Tue      │ Wed      │ Thu      │ Fri      │
├─────────┼──────────┼──────────┼──────────┼──────────┼──────────┤
│ 9-10    │ Theory   │          │ Lab      │ Theory   │ Seminar  │
│         │ CS301    │          │ CS302    │ CS303    │ CS304    │
│         │ Dr. John │          │ Room 201 │ Dr. Jane │ Room 105 │
│         │ Room 301 │          │          │ Room 302 │          │
├─────────┼──────────┼──────────┼──────────┼──────────┼──────────┤
│ 10-11   │ Lab      │ Theory   │          │          │ Theory   │
│         │ CS302    │ CS301    │          │          │ CS305    │
│         │ Room 202 │ Dr. John │          │          │ Dr. Bob  │
│         │ Grp 1    │ Room 301 │          │          │ Room 303 │
└─────────┴──────────┴──────────┴──────────┴──────────┴──────────┘
```

**Features**:
- Color-coded by slot type (Theory white, Lab light blue, GAP gray)
- Teacher name displayed
- Room assignment shown
- Lab group indicator

**Interactions**:
- Click slot → Show details
- Edit slot (Admin only)
- Delete slot (Admin only)
- Generate PDF

---

#### By Teacher View

**Purpose**: View complete timetable for a teacher

**Display**:
```
Teacher: Dr. John - CSE Department

Mon 9-10 (45 mins) → CS301 Theory - CSE-A-3B - Room 301
Mon 10-11 (60 mins) → CS301 Theory - CSE-C-3B - Room 302
Tue 11-12 (60 mins) → CS303 Lab - CSE-B-3B - Room 202
...

Workload Summary:
├─ Hours Per Week: 18
├─ Assigned Hours: 14.5
└─ Workload: 81% 🟠 (Heavy)
```

**Features**:
- Chronological slot listing
- Workload indicator
- Available time slots highlighted
- Substitution history

**Benefits**:
- Teachers can plan effectively
- See total workload
- Identify scheduling gaps
- Easy conflict spotting

---

### 3.3 Auto-Generation Algorithm

**Purpose**: Automatically generate optimized timetable

**Algorithm Steps**:
```
1. Input: Semester, Classes, Teachers, Subjects, Rooms
2. Generate possible slot combinations
3. For each combination:
   a. Check teacher availability
   b. Check room availability
   c. Check class availability
   d. Check workload balance
4. Rank valid combinations by score:
   - Preferred teacher (primary assigned)
   - Preferred time slots
   - Workload balance
   - Room type match
   - Minimize gaps
5. Select top combinations
6. Persist to database
```

**Constraints Handled**:
- Teacher can't teach multiple classes simultaneously
- Room can't exceed capacity
- Each class gets required subjects
- Workload balanced across team
- Peak hours avoided when possible

**Workflow**:
```
Admin → Auto-Generate Timetable
  ├─ Select semester
  ├─ Select classes to schedule
  ├─ Set constraints:
  │  ├─ Preferred start time
  │  ├─ Preferred end time
  │  ├─ Max gaps between classes
  │  └─ Min workload balance threshold
  ├─ Click "Generate"
  ├─ System processes:
  │  ├─ Shows progress bar
  │  └─ Generates slots (2-3 seconds typical)
  ├─ Shows preview of conflicts
  ├─ Admin reviews and confirms
  └─ Slots created & logged
```

---

## ⚠️ Conflict Detection & Resolution

### 4.1 Conflict Types

#### Teacher Conflict
**Definition**: Teacher assigned to teach two classes simultaneously

**Detection Logic**:
```csharp
bool HasConflict = 
  teacher_in_slot_1.same_as(teacher_in_slot_2)
  AND slot_1.day == slot_2.day
  AND slot_1.time_overlaps_with(slot_2.time)
  AND slot_1.id != slot_2.id // exclude self when updating
```

**Example**:
```
Dr. Jane assigned to:
├─ Monday 10-11: CS301 Theory (CSE-A-3B) - Room 301
└─ Monday 10:30-11:30: CS302 Lab (CSE-C-3B) - Room 202
⚠️ CONFLICT: 30-minute overlap
```

#### Room Conflict
**Definition**: Room assigned to multiple classes simultaneously

**Detection Logic**:
```csharp
bool HasConflict = 
  room_in_slot_1.same_as(room_in_slot_2)
  AND slot_1.time_overlaps_with(slot_2.time)
  AND slot_1.day == slot_2.day
```

**Example**:
```
Room 301 assigned to:
├─ Monday 10-11: CS301 Theory (CSE-A-3B, Dr. Jane)
└─ Monday 10-11: SE301 Theory (CSE-B-3B, Dr. Bob)
⚠️ CONFLICT: Room double-booked
```

#### Class Conflict
**Definition**: Class assigned to two courses simultaneously

**Detection Logic**:
```csharp
bool HasConflict = 
  class_in_slot_1.same_as(class_in_slot_2)
  AND slot_1.time_overlaps_with(slot_2.time)
  AND slot_1.day == slot_2.day
```

**Example**:
```
CSE-A-3B assigned to:
├─ Monday 10-11: CS301 Theory (Dr. Jane, Room 301)
└─ Monday 10-11: CS302 Lab (Dr. Bob, Room 302)
⚠️ CONFLICT: Class in two places
```

### 4.2 Conflict Detection Modes

#### Real-Time Detection (Slot Creation)
```
Admin creates slot
    ↓
System checks all three conflict types
    ↓
CONFLICT FOUND
├─ Highlight conflicting slot(s)
├─ Show details:
│  ├─ Conflict type
│  ├─ Conflicting resources
│  ├─ Suggested resolution
│  └─ Reason
└─ Allow retry or force override (admin only)
```

#### Batch Detection (Semester Audit)
```
Admin clicks "Detect All Conflicts"
    ↓
System scans all slots in semester
    ↓
Generates comprehensive conflict report:
├─ Total conflicts: 5
├─ Teacher conflicts: 2
├─ Room conflicts: 2
├─ Class conflicts: 1
└─ Show accordion with grouped conflicts
     by affected resource
```

### 4.3 Conflict Resolution

**Manual Resolution**:
```
Admin views conflict
    ├─ Reviews details
    ├─ Chooses resolution:
    │  ├─ Option 1: Reschedule slot
    │  ├─ Option 2: Change teacher
    │  ├─ Option 3: Change room
    │  └─ Option 4: Cancel slot
    └─ Implement change
       └─ Conflict resolved & logged
```

**Auto-Resolution (Future Feature)**:
```
System attempts automatic resolution:
├─ Find alternative slot same day
├─ If not found, try adjacent days
├─ If resource busy, suggest alternative
├─ Present suggestion to admin
```

---

## 👨‍🏫 Substitution Management

### 5.1 Substitution Creation

**Purpose**: Handle teacher absences with substitute coverage

**Workflow**:
```
Teacher/Admin creates substitution
    ├─ Select timetable slot
    ├─ Enter date range (from/to)
    ├─ Enter absence reason
    ├─ System checks:
    │  ├─ IsUrgent flag (< 24hrs)
    │  └─ Available substitutes
    ├─ Select substitute teacher
    ├─ System verifies substitute availability
    ├─ Save substitution
    └─ Log & notify
       ├─ Original teacher notified
       ├─ Substitute informed
       └─ Admin dashboard updated
```

**Fields**:
```csharp
CreateSubstitutionRequest {
    TimetableSlotId: int,
    DateFrom: DateTime,
    DateTo: DateTime,
    Reason: string,
    OriginalTeacherId: int,
    SubstituteTeacherId: int
}
```

### 5.2 Substitute Selection

**Automatic Filtering**:
```
System filters available substitutes by:
├─ Can teach the subject? ✓
├─ Unoccupied during slot time? ✓
├─ Not already on substitution? ✓
├─ Marked available (IsAvailable=true)? ✓
└─ Show ordered by:
    ├─ Current workload (light load first)
    └─ Previous substitutions (frequency)
```

**Example**:
```
Substitutes available for CS301 Theory (Mon 10-11):
1. Dr. Alice (Workload 45%) - 3 previous subs
2. Dr. Emma (Workload 67%) - 1 previous sub
3. Dr. Michael (Workload 52%) - 0 previous subs
```

### 5.3 Substitution Status Tracking

**Status Lifecycle**:
```
Created (not yet approved)
    ↓
Approved (substitute confirmed)
    ↓
Active (within date range)
    ↓
Resolved (date range ended or cancelled)
```

**Urgency Indicators**:
- 🟢 **Green** - ≥ 2 weeks notice
- 🟡 **Yellow** - 2-7 days notice
- 🔴 **Red** - < 24 hours (Urgent)

---

## 📊 Reporting & Export

### 6.1 Timetable PDF Export

**Features**:
- Export class timetable to PDF
- Export teacher timetable to PDF
- Print-optimized layout
- A4 Landscape format (842x595 points)

**Class Timetable PDF**:
```
┌─────────────────────────────────────────────┐
│   CLASS TIMETABLE - 3rd Year CSE-A          │
│   Semester 1, 2024-25                       │
│   Generated: 30-Mar-2026, 14:30             │
├─────────────────────────────────────────────┤
│   Mon  Tue  Wed  Thu  Fri                   │
│ 9-10 [T]  [ ]  [L]  [T]  [S]                │
│ 10-11 [L]  [T]  [ ]  [ ]  [T]                │
│ 11-12 [T]  [P]  [T]  [L]  [ ]                │
├─────────────────────────────────────────────┤
│ Legend: T=Theory L=Lab P=Practical S=Seminar │
│ Printed by: Admin User, Page 1 of 1          │
└─────────────────────────────────────────────┘
```

**Teacher Timetable PDF**:
```
┌──────────────────────────────────────────┐
│   TEACHER TIMETABLE                      │
│   Dr. John - Computer Science Dept       │
│   Semester 1, 2024-25                    │
├──────────────────────────────────────────┤
│ Mon 9-10   | CS301 Theory  | CSE-A-3B    │
│            | Room 301      | 45 mins     │
│ Mon 10-11  | CS301 Theory  | CSE-C-3B    │
│            | Room 302      | 60 mins     │
│ Tue 11-12  | CS303 Lab     | CSE-B-3B    │
│            | Room 202      | 90 mins     │
├──────────────────────────────────────────┤
│ Workload: 18 hours/week                  │
│ Status: 81% (Heavy Load)                 │
└──────────────────────────────────────────┘
```

**PDF Generation**:
- Library: QuestPDF Community Edition
- Format: A4 Landscape
- Quality: 300 DPI
- Font: Times New Roman, 10pt
- Optimization: For web and print

### 6.2 Conflict Report Export

**Features**:
- Export conflict summary to PDF
- Grouped by conflict type
- Show conflicting resources and recommendations
- Include resolution status

**Report Structure**:
```
┌────────────────────────────────────────┐
│  CONFLICT ANALYSIS REPORT              │
│  Semester 1, 2024-25                   │
│  Generated: 30-Mar-2026                │
├────────────────────────────────────────┤

EXECUTIVE SUMMARY
├─ Total Conflicts: 5
├─ Critical (pending resolution): 3
├─ Resolved: 2
└─ Success Rate: 60%

TEACHER CONFLICTS (2)
├─ Dr. John
│  └─ Monday 10-11: CS301 + CS302 overlap
├─ Dr. Jane
│  └─ Wednesday 14-15: CS303 + SE101 overlap

ROOM CONFLICTS (2)
├─ Room 301
│  └─ Thursday 10-11: CSE-A-3B + CSE-C-3B
├─ Room 202 (Lab)
│  └─ Friday 9-10: CS302 Lab + CS304 Lab

CLASS CONFLICTS (1)
├─ CSE-B-3B
│  └─ Tuesday 11-12: CS301 + SE101

RECOMMENDATIONS
├─ Reschedule Dr. John's CS301 to Tuesday 11
├─ Move Room 301 conflict to Friday 14
└─ Swap CSE-B-3B's SE101 to Wednesday
```

### 6.3 Dashboard Display

**Admin Dashboard**:
```
Plannify Dashboard
═══════════════════════════════════
📊 Quick Statistics
├─ Active Semester: Semester 1, 2024-25
├─ Total Classes: 24
├─ Total Teachers: 45
├─ Total Rooms: 35
├─ Timetable Coverage: 92%
└─ Conflicts Outstanding: 3

⚠️ Critical Alerts
├─ 3 conflicts require resolution
├─ 2 urgent substitutions pending
└─ 5 teachers over workload limit

📈 Recent Activity
├─ Slots Created Today: 12
├─ Changes Made: 8
└─ Last Activity: 14:23 (2 mins ago)

📅 Upcoming Events
├─ Next semester starts: Jun 1, 2025
└─ Academic year ends: Jul 31, 2025
```

---

## 📊 Dashboard & Analytics

### 7.1 SuperAdmin Dashboard

Features:
- System health overview
- User activity monitoring
- Database statistics
- Scheduled tasks status

### 7.2 Admin Dashboard

Features:
- Timetable status
- Conflict statistics
- Workload distribution
- Recent changes audit log

### 7.3 Teacher Dashboard

Features:
- My timetable
- Assigned classes
- Substitution history
- Upcoming classes

---

## 🔄 Advanced Workflows

### Weekly Timetable Update Workflow

```
Monday Morning
    ├─ Admin checks dashboard
    ├─ Reviews any scheduling changes needed
    ├─ Creates new slots if needed
    ├─ Resolves outstanding conflicts
    ├─ System detects teacher absences
    ├─ Creates substitutions as needed
    ├─ Notifies affected teachers
    └─ Publish updated timetable
```

### End-of-Semester Closure

```
2 Weeks Before Semester End
    ├─ Disable new slot creation (read-only mode)
    ├─ Archive current timetable
    ├─ Generate final statistics
    ├─ Export all timetables
    └─ Email to all stakeholders
       After Semester End
       ├─ Archive conflict reports
       ├─ Finalize audit logs
       └─ Prepare for next semester
```

---

**Last Updated**: March 30, 2026  
**Version**: 1.0.0  
**Status**: Production Ready
