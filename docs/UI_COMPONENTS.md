# Plannify UI Components Documentation

## 🎨 Razor Pages & UI Structure

This document provides comprehensive documentation of all Razor Pages, layouts, and UI components in Plannify.

---

## 🏗️ Layout Architecture

### Main Layout Hierarchy

```
_Layout.cshtml (Base Layout)
├── _Header.cshtml (Navigation)
├── _Sidebar.cshtml (Menu)
├── _ViewStart.cshtml (Auto-applies layout)
└── _ViewImports.cshtml (Global directives)

_AuthLayout.cshtml (Auth Pages Only)
└── Login, Logout, ChangePassword, AccessDenied

_AdminLayout.cshtml (Admin Dashboard)
├── Admin headers
├── Admin navigation
└── Audit trail footer
```

---

## 📄 Shared Layouts

### `_Layout.cshtml` - Main Layout

**Purpose**: Base layout for all authenticated pages

**Components**:
- Header with logo and user menu
- Sidebar with navigation
- Main content area
- Footer with copyright

**Features**:
- Responsive design (Bootstrap 5)
- Mobile-friendly navigation collapse
- User roles displayed
- Logout option in menu

**Usage**:
```html
<!-- Set layout in page -->
@{
    Layout = "_Layout";
}
```

### `_AuthLayout.cshtml` - Authentication Layout

**Purpose**: Layout for login, logout, and access denied pages

**Characteristics**:
- Minimal layout (no sidebar)
- Centered form presentation
- No navigation menu
- Focus on form

**Pages Using**:
- Account/Login/Index
- Account/Logout/Index
- Account/AccessDenied
- Account/ChangePassword/Index

---

## 🔐 Authentication Pages

### `Pages/Account/Login/Index.cshtml`

**Purpose**: User login interface

**Elements**:
```html
<div class="login-container">
    <form method="post" class="login-form">
        <!-- Email input -->
        <div class="mb-3">
            <label for="email">Email Address</label>
            <input type="email" id="email" name="email" required>
        </div>
        
        <!-- Password input -->
        <div class="mb-3">
            <label for="password">Password</label>
            <input type="password" id="password" name="password" required>
        </div>
        
        <!-- Remember me -->
        <div class="form-check mb-3">
            <input type="checkbox" id="rememberMe" name="rememberMe">
            <label for="rememberMe">Remember me</label>
        </div>
        
        <!-- Submit button -->
        <button type="submit" class="btn btn-primary w-100">Login</button>
    </form>
    
    <!-- Error display -->
    @if (!ViewData.ModelState.IsValid)
    {
        <div class="alert alert-danger">
            @Html.ValidationSummary()
        </div>
    }
</div>
```

**Features**:
- Email and password validation
- "Remember me" checkbox
- Error message display
- Responsive form layout

**Workflow**:
1. User enters email and password
2. Form submits to login handler
3. ASP.NET Identity validates credentials
4. On success: Redirect to dashboard
5. On failure: Show error, allow retry
6. After 5 failures: Account locked for 5 minutes

---

### `Pages/Account/ChangePassword/Index.cshtml`

**Purpose**: Allow users to change their password

**Form Elements**:
- Current password field
- New password field (with requirements)
- Confirm password field
- Submit button

**Validation Rules**:
- Current password matches
- New password meets policy (8+ chars, uppercase, lowercase, number, special)
- Passwords match

---

## 👨‍🏫 Admin Dashboard Pages

### `Pages/Admin/Dashboard/Index.cshtml`

**Purpose**: Admin overview and quick statistics

**Layout**: Uses `_AdminLayout`

**Content Sections**:

1. **Quick Statistics**:
   ```html
   <div class="row">
       <div class="col-md-3">
           <div class="card stat-card">
               <h5>Active Semester</h5>
               <p class="stat-value">@Model.ActiveSemester</p>
           </div>
       </div>
       <div class="col-md-3">
           <div class="card stat-card">
               <h5>Total Classes</h5>
               <p class="stat-value">@Model.TotalClasses</p>
           </div>
       </div>
       <!-- More stats -->
   </div>
   ```

2. **Critical Alerts**:
   ```html
   <div class="alert alert-warning">
       <strong>@Model.ConflictCount</strong> conflicts require resolution
   </div>
   ```

3. **Recent Activity**:
   - List of recent changes (create, update, delete)
   - User attribution
   - Timestamp

4. **Workload Summary**:
   - Teacher workload distribution
   - Color-coded status (green/orange/red)

---

## 🏢 Master Data Management Pages

### `Pages/Admin/Departments/Index.cshtml`

**Purpose**: CRUD operations for departments

**Table Columns**:
| Column | Content |
|--------|---------|
| Code | Department code (unique) |
| Name | Department name |
| Location | Physical location |
| Teachers | Count of associated teachers |
| Subjects | Count of subjects offered |
| Actions | Edit/Delete buttons |

**Buttons**:
- "Add New Department" → Create form
- Edit → Modal with form
- Delete → Confirmation modal

**Form Fields** (Create/Edit):
```html
<form method="post">
    <div class="form-group">
        <label>Code</label>
        <input type="text" name="Code" pattern="[A-Z0-9]{1,10}" required>
    </div>
    <div class="form-group">
        <label>Name</label>
        <input type="text" name="Name" maxlength="200" required>
    </div>
    <div class="form-group">
        <label>Description</label>
        <textarea name="Description" rows="3"></textarea>
    </div>
    <div class="form-group">
        <label>Location</label>
        <input type="text" name="Location" maxlength="500">
    </div>
    <button type="submit" class="btn btn-primary">Save</button>
    <a href="Index" class="btn btn-secondary">Cancel</a>
</form>
```

**Business Logic**:
- SuperAdmin only access: `[Authorize(Roles = "SuperAdmin")]`
- Cannot delete if references exist
- Audit logging on all changes
- Flash messages (TempData) for feedback

---

### `Pages/Admin/Teachers/Index.cshtml`

**Purpose**: Manage faculty members and workload

**Table Columns**:
| Column | Content | Notes |
|--------|---------|-------|
| Name | Teacher name | Clickable for profile |
| Email | Email address | |
| Department | Associated department | |
| Hours/Week | Teaching hours | |
| Workload | Workload percentage | Color-coded |
| Actions | Edit/Delete/Profile | |

**Workload Color Coding**:
```css
.workload-green { background-color: #28a745; } /* 0-70% */
.workload-orange { background-color: #ffc107; } /* 71-90% */
.workload-red { background-color: #dc3545; } /* 91-100% */
```

**Teacher Profile Modal**:
```html
<div class="modal fade" id="profileModal">
    <div class="modal-dialog">
        <div class="modal-content">
            <h5>Teacher Profile - @Model.Name</h5>
            
            <div class="profile-section">
                <h6>Personal Info</h6>
                <p>Email: @Model.Email</p>
                <p>Employee ID: @Model.EmployeeId</p>
            </div>
            
            <div class="profile-section">
                <h6>Workload</h6>
                <p>Total Hours/Week: @Model.HoursPerWeek</p>
                <p>Assigned Hours: @Model.AssignedHours</p>
                <div class="progress">
                    <div class="progress-bar @Model.WorkloadClass" 
                         style="width: @Model.WorkloadPercentage%">
                        @Model.WorkloadPercentage%
                    </div>
                </div>
            </div>
            
            <div class="profile-section">
                <h6>Timetable</h6>
                <ul>
                @foreach (var slot in Model.TimetableSlots)
                {
                    <li>
                        @slot.Day @slot.StartTime - @slot.EndTime
                        (@slot.Subject, @slot.ClassName)
                    </li>
                }
                </ul>
            </div>
            
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                    Close
                </button>
                <button type="button" class="btn btn-primary" onclick="linkAccount()">
                    Link to System Account
                </button>
            </div>
        </div>
    </div>
</div>
```

---

### `Pages/Admin/Subjects/Index.cshtml`

**Purpose**: Manage academic subjects

**Features**:
- Multi-filter dropdown (Department, Type, Semester)
- Table with all subjects
- Create/Edit/Delete operations

**Filters**:
```html
<div class="row mb-3">
    <div class="col-md-3">
        <select name="departmentId" id="departmentFilter" class="form-control">
            <option value="">All Departments</option>
            @foreach (var dept in Model.Departments)
            {
                <option value="@dept.Id">@dept.Name</option>
            }
        </select>
    </div>
    <div class="col-md-3">
        <select name="type" id="typeFilter" class="form-control">
            <option value="">All Types</option>
            <option>Theory</option>
            <option>Lab</option>
            <option>Practical</option>
            <option>Seminar</option>
        </select>
    </div>
    <button class="btn btn-primary">Filter</button>
</div>
```

---

## 📅 Timetable Pages

### `Pages/Admin/Timetable/ByClass/Index.cshtml`

**Purpose**: View timetable organized by class

**Layout**: Grid with days × time slots

**Color Coding** (by slot type):
```css
.slot-theory { background-color: #ffffff; }     /* White */
.slot-lab { background-color: #e8f4f8; }        /* Light blue */
.slot-practical { background-color: #f0f0f0; }  /* Light gray */
.slot-gap { background-color: #f0f0f0; }        /* Empty slot */
```

**Grid Structure**:
```html
<div class="timetable-grid">
    <div class="time-header">
        <div class="day-header">9-10</div>
        <div class="day-header">10-11</div>
        <!-- Time slots -->
    </div>
    
    <div class="day-row">
        <div class="day-label">Monday</div>
        <div class="slot slot-theory" data-slot-id="5">
            <div class="slot-subject">CS301 Theory</div>
            <div class="slot-teacher">Dr. John</div>
            <div class="slot-room">Room 301</div>
        </div>
        <!-- More slots -->
    </div>
</div>
```

**Slot Details Modal** (on click):
```html
<div class="modal fade" id="slotDetails">
    <div class="modal-dialog">
        <div class="modal-content">
            <h5>Timetable Slot</h5>
            <div class="slot-info">
                <p><strong>Day/Time:</strong> @Model.Day @Model.StartTime - @Model.EndTime</p>
                <p><strong>Class:</strong> @Model.ClassName</p>
                <p><strong>Teacher:</strong> @Model.TeacherName</p>
                <p><strong>Subject:</strong> @Model.SubjectName</p>
                <p><strong>Room:</strong> @Model.RoomName</p>
                <p><strong>Type:</strong> @Model.SlotType</p>
                @if (Model.IsLabSession)
                {
                    <p><strong>Lab Group:</strong> @Model.LabGroupTag</p>
                }
            </div>
            <div class="modal-footer">
                <button class="btn btn-primary" onclick="editSlot()">Edit</button>
                <button class="btn btn-danger" onclick="deleteSlot()">Delete</button>
            </div>
        </div>
    </div>
</div>
```

---

### `Pages/Admin/Timetable/Create/Index.cshtml`

**Purpose**: Create new timetable slots

**Form Sections**:

1. **Slot Information**:
   ```html
   <div class="form-group">
       <label>Semester</label>
       <select name="semesterId" required>
           <option value="">Select...</option>
           @foreach (var sem in Model.Semesters)
           {
               <option value="@sem.Id">@sem.Name</option>
           }
       </select>
   </div>
   
   <div class="form-group">
       <label>Day</label>
       <select name="day" required>
           <option>Monday</option>
           <option>Tuesday</option>
           <!-- etc -->
       </select>
   </div>
   
   <div class="form-row">
       <div class="form-group col-md-6">
           <label>Start Time</label>
           <input type="time" name="startTime" required>
       </div>
       <div class="form-group col-md-6">
           <label>End Time</label>
           <input type="time" name="endTime" required>
       </div>
   </div>
   ```

2. **Resource Assignment**:
   ```html
   <div class="form-group">
       <label>Slot Type</label>
       <select name="slotType" onchange="updateResourceOptions()">
           <option value="Theory">Theory</option>
           <option value="Lab">Lab</option>
           <option value="Practical">Practical</option>
           <!-- etc -->
       </select>
   </div>
   
   <div class="form-group">
       <label>Class</label>
       <select name="classBatchId" required>
           <option value="">Select...</option>
           @foreach (var cls in Model.Classes)
           {
               <option value="@cls.Id">@cls.Name</option>
           }
       </select>
   </div>
   
   <div class="form-group">
       <label>Teacher</label>
       <select name="teacherId" id="teacherSelect">
           <option value="">Select...</option>
           @foreach (var teacher in Model.Teachers)
           {
               <option value="@teacher.Id">@teacher.Name</option>
           }
       </select>
       <span class="help-text">Real-time conflict check</span>
   </div>
   
   <div class="form-group">
       <label>Subject</label>
       <select name="subjectId" id="subjectSelect">
           <option value="">Select...</option>
           @foreach (var subject in Model.Subjects)
           {
               <option value="@subject.Id">@subject.Name</option>
           }
       </select>
   </div>
   
   <div class="form-group">
       <label>Room</label>
       <select name="roomId" id="roomSelect">
           <option value="">Select...</option>
           @foreach (var room in Model.Rooms)
           {
               <option value="@room.Id">@room.Name (@room.Capacity)</option>
           }
       </select>
   </div>
   ```

3. **Lab Configuration** (if Lab type selected):
   ```html
   <div class="form-group" id="labOptions" style="display:none;">
       <label>Lab Group Tag</label>
       <input type="text" name="labGroupTag" placeholder="e.g., Group A, Group B">
   </div>
   ```

**Conflict Detection** (AJAX):
```javascript
document.getElementById('teacherSelect').addEventListener('change', async function() {
    const teacherId = this.value;
    const day = document.querySelector('[name="day"]').value;
    const startTime = document.querySelector('[name="startTime"]').value;
    const endTime = document.querySelector('[name="endTime"]').value;
    
    const response = await fetch('/api/conflicts/check-teacher', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ teacherId, day, startTime, endTime })
    });
    
    const data = await response.json();
    
    if (data.hasConflict) {
        showWarning('WARNING: Teacher has conflict');
    } else {
        clearWarning();
    }
});
```

---

### `Pages/Admin/Timetable/Conflicts/Index.cshtml`

**Purpose**: View and resolve scheduling conflicts

**Layout**: Accordion with conflict grouping

**Accordion Sections**:

1. **Teacher Conflicts**:
   ```html
   <div class="accordion-item">
       <h2 class="accordion-header">
           <button class="accordion-button" type="button" 
                   data-bs-toggle="collapse" data-bs-target="#teacherConflicts">
               Teacher Conflicts (@Model.TeacherConflicts.Count)
           </button>
       </h2>
       <div id="teacherConflicts" class="accordion-collapse collapse">
           <div class="accordion-body">
               @foreach (var conflict in Model.TeacherConflicts)
               {
                   <div class="conflict-item">
                       <h5>@conflict.TeacherName</h5>
                       <p>@conflict.Day @conflict.Time1 & @conflict.Time2</p>
                       <div class="conflict-slots">
                           <div class="conflict-slot">
                               @conflict.Slot1.Subject (@conflict.Slot1.Class)
                           </div>
                           <div class="vs">VS</div>
                           <div class="conflict-slot">
                               @conflict.Slot2.Subject (@conflict.Slot2.Class)
                           </div>
                       </div>
                       <div class="conflict-actions">
                           <button onclick="resolveConflict(@conflict.Id)" 
                                   class="btn btn-sm btn-primary">
                               Resolve
                           </button>
                           <button onclick="ignoreConflict(@conflict.Id)" 
                                   class="btn btn-sm btn-secondary">
                               Ignore
                           </button>
                       </div>
                   </div>
               }
           </div>
       </div>
   </div>
   ```

2. **Room Conflicts** - Similar structure
3. **Class Conflicts** - Similar structure

**Export to PDF** button:
```html
<a href="@Url.Action("ExportPdf")" class="btn btn-danger" target="_blank">
    <i class="fas fa-file-pdf"></i> Export Report
</a>
```

---

## 🔄 Substitution Pages

### `Pages/Admin/Substitutions/Index.cshtml`

**Purpose**: Manage teacher substitutions

**Filter & Search**:
```html
<div class="row mb-3">
    <div class="col-md-4">
        <input type="text" class="form-control" 
               placeholder="Search by teacher..." 
               onkeyup="filterSubstitutions()">
    </div>
    <div class="col-md-3">
        <select class="form-control" onchange="filterByStatus()">
            <option value="">All Status</option>
            <option value="urgent">Urgent (< 24hrs)</option>
            <option value="active">Active</option>
            <option value="resolved">Resolved</option>
        </select>
    </div>
    <button class="btn btn-primary" onclick="createNew()">Add Substitution</button>
</div>
```

**Substitutions Table**:

| Column | Content |
|--------|---------|
| Date Range | From - To dates |
| Original Teacher | Name & email |
| Substitute Teacher | Name & email (if assigned) |
| Urgency | Badge (Red/Gray/Green) |
| Status | Active/Resolved/Pending |
| Reason | Leave reason |
| Actions | Edit/Delete/Resolve |

**Create/Edit Form**:
```html
<form method="post" class="substitution-form">
    <div class="form-group">
        <label>Timetable Slot</label>
        <select name="timetableSlotId" required onchange="loadSlotDetails()">
            <option value="">Select...</option>
            @foreach (var slot in Model.AvailableSlots)
            {
                <option value="@slot.Id">
                    @slot.Day @slot.StartTime-@slot.EndTime - @slot.ClassName
                </option>
            }
        </select>
    </div>
    
    <div class="form-group">
        <label>Original Teacher</label>
        <input type="text" class="form-control" readonly id="originalTeacher">
    </div>
    
    <div class="form-group">
        <label>Date Range</label>
        <div class="form-row">
            <div class="col-md-6">
                <input type="date" name="dateFrom" required>
            </div>
            <div class="col-md-6">
                <input type="date" name="dateTo" required>
            </div>
        </div>
        <small class="help-text" id="urgencyText"></small>
    </div>
    
    <div class="form-group">
        <label>Reason</label>
        <textarea name="reason" rows="2" class="form-control"></textarea>
    </div>
    
    <div class="form-group">
        <label>Substitute Teacher</label>
        <select name="substituteTeacherId" required id="substituteSelect">
            <option value="">Select...</option>
        </select>
        <small class="help-text">Only available teachers shown</small>
    </div>
    
    <div class="form-actions">
        <button type="submit" class="btn btn-primary">Save</button>
        <a href="Index" class="btn btn-secondary">Cancel</a>
    </div>
</form>
```

**AJAX - Load Available Substitutes**:
```javascript
document.getElementById('timetableSlotId').addEventListener('change', async function() {
    const slotId = this.value;
    
    const response = await fetch(`/api/substitutions/available-substitutes/${slotId}`);
    const substitutes = await response.json();
    
    const select = document.getElementById('substituteSelect');
    select.innerHTML = '<option value="">Select...</option>';
    
    substitutes.forEach(sub => {
        const option = document.createElement('option');
        option.value = sub.id;
        option.textContent = `${sub.name} (Workload: ${sub.workload}%)`;
        select.appendChild(option);
    });
});
```

---

## 📊 Common UI Patterns

### Modal Confirmation

```html
<!-- Delete confirmation modal -->
<div class="modal fade" id="deleteConfirmModal">
    <div class="modal-dialog modal-sm">
        <div class="modal-content">
            <div class="modal-header">
                <h5>Confirm Delete</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
            </div>
            <div class="modal-body">
                Are you sure you want to delete this <span id="entityType"></span>?
                <br><small class="text-muted">This action cannot be undone.</small>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" 
                        data-bs-dismiss="modal">Cancel</button>
                <button type="button" class="btn btn-danger" onclick="confirmDelete()">
                    Delete
                </button>
            </div>
        </div>
    </div>
</div>
```

### Flash Messages

```html
<!-- Success message -->
<div class="alert alert-success alert-dismissible fade show">
    @TempData["Success"]
    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
</div>

<!-- Error message -->
<div class="alert alert-danger alert-dismissible fade show">
    @TempData["Error"]
    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
</div>
```

### Loading Spinner

```html
<div class="spinner-border">
    <span class="visually-hidden">Loading...</span>
</div>
```

### Status Badge

```html
<!-- Workload status -->
<span class="badge bg-success">Normal (45%)</span>
<span class="badge bg-warning">Heavy (75%)</span>
<span class="badge bg-danger">Overloaded (95%)</span>

<!-- Urgency status -->
<span class="badge bg-danger">Urgent</span>
<span class="badge bg-secondary">Routine</span>
```

---

**Last Updated**: March 30, 2026  
**Version**: 1.0.0  
**Framework**: ASP.NET Razor Pages with Bootstrap 5
