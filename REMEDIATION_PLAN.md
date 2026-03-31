# 🔧 ACCEPTANCE TEST AUDIT - REMEDIATION PLAN

**Status**: Ready for Implementation  
**Priority**: URGENT (5 Critical Blockers)  
**Estimated Effort**: 2-3 weeks

---

## 🔴 CRITICAL BLOCKERS (MUST FIX BEFORE PROD)

### CB-001: PDF Export Not Integrated
- **Issue**: PdfExportService.cs exists but never called; no UI buttons; no endpoints
- **Files to Modify**:
  - [ ] Create `Controllers/ReportController.cs` - Add endpoints:
    - POST `/api/reports/timetable-by-class`
    - POST `/api/reports/timetable-by-teacher`
    - POST `/api/reports/conflicts`
  - [ ] Modify `TimetableSlotService.cs` - Add method:
    - `GenerateConflictReportAsync()` - Call PdfExportService
  - [ ] Add UI buttons to Pages:
    - ✋ `Pages/Admin/Timetable/Index.cshtml` - "Export PDF" button
    - ✋ `Pages/Admin/Dashboard/Index.cshtml` - "Generate Report" button
- **Testing**:
  - [ ] Test PDF generation for various data
  - [ ] Test endpoint returns correct content-type
  - [ ] Test file download in browser
- **Effort**: 2 days
- **Reference**: PROJECT_OVERVIEW.md, FEATURES.md line 234
- **Status**: 🔴 NOT STARTED

---

### CB-002: Audit Logging Disconnected
- **Issue**: AuditService designed but never called from CRUD operations
- **Files to Modify**:
  - [ ] `TeacherService.cs`
    - Add to CreateAsync: `await _auditService.LogAsync("CREATE", "Teacher", ...)`
    - Add to UpdateAsync: `await _auditService.LogAsync("UPDATE", "Teacher", ...)`
    - Add to DeleteAsync: `await _auditService.LogAsync("DELETE", "Teacher", ...)`
  - [ ] `DepartmentService.cs` - Same pattern
  - [ ] `RoomService.cs` - Same pattern
  - [ ] `SubjectService.cs` - Same pattern
  - [ ] `SubstitutionService.cs` - Same pattern
  - [ ] `TimetableSlotService.cs` - Same pattern
  - [ ] `AcademicYearService.cs` - Same pattern
  - [ ] `SemesterService.cs` - Same pattern
  - [ ] `ClassBatchService.cs` - Same pattern
  - [ ] Capture OldValues in Updates:
    ```csharp
    var oldValues = JsonSerializer.Serialize(existing);
    var newValues = JsonSerializer.Serialize(request);
    await _auditService.LogAsync("UPDATE", "Teacher", id.ToString(), oldValues, newValues);
    ```
- **Testing**:
  - [ ] Create operation logs correctly
  - [ ] Update operation captures before/after
  - [ ] Delete operation recorded
  - [ ] Query AuditLog table - verify entries
- **Effort**: 2-3 hours
- **Reference**: DATABASE_SCHEMA.md, AuditLog entity
- **Status**: 🔴 NOT STARTED

---

### CB-003: No Conflict Feedback UI
- **Issue**: ConflictDetector finds conflicts but user doesn't see error
- **Files to Modify**:
  - [ ] `Pages/Admin/Timetable/Create.cshtml` - Add error display:
    ```html
    @if (!string.IsNullOrEmpty(Model.ErrorMessage))
    {
        <div class="alert alert-danger alert-dismissible fade show">
            <strong>Conflict Detected!</strong>
            @Model.ErrorMessage
        </div>
    }
    ```
  - [ ] `TimetableSlotService.cs` - Modify CreateAsync:
    ```csharp
    var conflict = await _conflictDetector.CheckTeacherConflictAsync(...);
    if (conflict.HasConflict)
        return Result<TimetableSlotDto>.Failure(conflict.Message);
    ```
  - [ ] Return detailed conflict info in DTO
- **Testing**:
  - [ ] Try creating slot with teacher conflict - see error
  - [ ] Try creating slot with room conflict - see error
  - [ ] Try creating slot with class conflict - see error
  - [ ] Verify error message is clear and actionable
- **Effort**: 1 day
- **Reference**: FEATURES.md line 214-230
- **Status**: 🔴 NOT STARTED

---

### CB-004: Workload Summary Missing
- **Issue**: Method `GetWorkloadSummaryAsync()` mentioned in API docs but not implemented
- **Files to Modify**:
  - [ ] `Application/Contracts/ITeacherService.cs` - Add interface:
    ```csharp
    Task<Result<List<TeacherWorkloadSummaryDto>>> GetWorkloadSummaryAsync();
    ```
  - [ ] `Application/Services/TeacherService.cs` - Implement method:
    ```csharp
    public async Task<Result<List<TeacherWorkloadSummaryDto>>> GetWorkloadSummaryAsync()
    {
        // Get active semester
        var activeSemester = await GetActiveSemesterAsync();
        if (activeSemester == null)
            return Result<List<TeacherWorkloadSummaryDto>>.Failure("No active semester");
        
        var teachers = await _repository.GetAllAsync();
        var summaries = new List<TeacherWorkloadSummaryDto>();
        
        foreach (var teacher in teachers)
        {
            var allocatedHours = await _repository.GetAllocatedHoursAsync(
                teacher.Id, activeSemester.Id);
            var workloadPct = (allocatedHours / teacher.MaxWeeklyHours) * 100m;
            
            summaries.Add(new TeacherWorkloadSummaryDto
            {
                Id = teacher.Id,
                Name = teacher.FullName,
                MaxHours = teacher.MaxWeeklyHours,
                AssignedHours = allocatedHours,
                WorkloadPercentage = workloadPct,
                Status = GetWorkloadStatus(workloadPct), // Green/Orange/Red
                TimetableSlotsCount = teacher.TimetableSlots?.Count ?? 0
            });
        }
        
        return Result<List<TeacherWorkloadSummaryDto>>.Success(summaries);
    }
    ```
  - [ ] `Application/DTOs/TeacherWorkloadSummaryDto.cs` - Create DTO
  - [ ] Add to Dashboard controller to display
- **Testing**:
  - [ ] Calculate workload correctly
  - [ ] Verify percentage is 0-100%
  - [ ] Display on dashboard
- **Effort**: 4 hours
- **Reference**: API_DOCUMENTATION.md, FEATURES.md
- **Status**: 🔴 NOT STARTED

---

### CB-005: AJAX Room Availability Endpoint Missing
- **Issue**: Documented in FEATURES.md but endpoint doesn't exist
- **Files to Create**:
  - [ ] `Controllers/RoomsController.cs` - Add endpoint:
    ```csharp
    [HttpPost("api/rooms/check-availability")]
    public async Task<IActionResult> CheckAvailability(
        [FromBody] CheckRoomAvailabilityRequest request)
    {
        var conflict = await _conflictDetector.CheckRoomConflictAsync(
            request.RoomId, request.Day, request.StartTime, 
            request.EndTime, request.SemesterId);
        
        return Ok(new { isAvailable = !conflict.HasConflict });
    }
    ```
  - [ ] Create request DTO:
    ```csharp
    public class CheckRoomAvailabilityRequest
    {
        public int RoomId { get; set; }
        public string Day { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int SemesterId { get; set; }
    }
    ```
- **Testing**:
  - [ ] Call endpoint with available room - returns true
  - [ ] Call endpoint with occupied room - returns false
  - [ ] Test all days of week
- **Effort**: 4 hours
- **Reference**: FEATURES.md line 119
- **Status**: 🔴 NOT STARTED

---

## 🟠 HIGH PRIORITY (Should fix before prod)

### HP-001: Auto-Generation Algorithm Incomplete
- **Issue**: SchedulingService exists but algorithm not fully implemented per spec
- **Files to Review**: `/Plannify/Services/SchedulingService.cs`
- **Missing**:
  - [ ] Step 1: Input validation (semester, classes, teachers, rooms)
  - [ ] Step 2: Generate possible combinations
  - [ ] Step 3: Apply constraints (teacher/room/class availability)
  - [ ] Step 4: Rank by score (preferred teachers, times, workload balance)
  - [ ] Step 5: Select top combinations
  - [ ] Step 6: Persist to database
- **Testing**:
  - [ ] Test with simple dataset (1 class, 1 teacher, 1 room)
  - [ ] Verify no conflicts in generated schedule
  - [ ] Test workload balance
  - [ ] Performance test with large dataset
- **Effort**: 3-5 days
- **Reference**: FEATURES.md line 234-279
- **Status**: 🟠 INCOMPLETE

---

### HP-002: Pagination Missing
- **Issue**: All GetAllAsync methods return all records - performance risk
- **Affected Services**:
  - [ ] TeacherService.GetAllAsync
  - [ ] DepartmentService.GetAllAsync
  - [ ] RoomService.GetAllAsync
  - [ ] SubjectService.GetAllAsync
  - [ ] TimetableSlotService.GetAllAsync
- **Implementation Pattern**:
  ```csharp
  public async Task<Result<PaginatedResult<T>>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
  {
      var skip = (pageNumber - 1) * pageSize;
      var items = await _repository.GetAllAsync(skip, pageSize);
      var total = await _repository.CountAsync();
      
      return Result<PaginatedResult<T>>.Success(
          new PaginatedResult<T>
          {
              Items = items,
              PageNumber = pageNumber,
              PageSize = pageSize,
              Total = total,
              Pages = (int)Math.Ceiling(total / (double)pageSize)
          });
  }
  ```
- **Testing**:
  - [ ] Test page 1
  - [ ] Test page 2
  - [ ] Test last page
  - [ ] Test out-of-range page
- **Effort**: 2 hours
- **Blocked By**: None
- **Status**: 🟠 NOT STARTED

---

### HP-003: Performance Caching Missing
- **Issue**: No caching layer - repeated queries not optimized
- **Implement**:
  - [ ] Add IMemoryCache to Program.cs
  - [ ] Cache active academic year/semester (invalidate on update)
  - [ ] Cache department list (24h TTL)
  - [ ] Cache teacher list (24h TTL)
  - [ ] Cache room list (24h TTL)
  - [ ] Cache subject list (24h TTL)
- **Code Pattern**:
  ```csharp
  public async Task<Result<IEnumerable<DepartmentDto>>> GetAllDepartmentsAsync()
  {
      var cacheKey = "all_departments";
      if (_cache.TryGetValue(cacheKey, out List<DepartmentDto>? cached))
          return Result<IEnumerable<DepartmentDto>>.Success(cached);
      
      var departments = await _repository.GetAllAsync();
      var dtos = _mapper.Map<List<DepartmentDto>>(departments);
      
      _cache.Set(cacheKey, dtos, TimeSpan.FromHours(24));
      return Result<IEnumerable<DepartmentDto>>.Success(dtos);
  }
  ```
- **Effort**: 1 day
- **Status**: 🟠 NOT STARTED

---

### HP-004: Year Duration Validation Missing
- **Issue**: Academic year should be >= 365 days, not validated
- **Files to Modify**:
  - [ ] `Application/Services/AcademicYearService.cs` - CreateAsync:
    ```csharp
    var durationDays = (request.EndDate - request.StartDate).TotalDays;
    if (durationDays < 365)
        return Result<AcademicYearDto>.Failure(
            "Academic year must span at least 365 days");
    ```
  - [ ] Add same validation to UpdateAsync
- **Testing**:
  - [ ] Try creating year with < 365 days - fails
  - [ ] Try creating year with 365 days - succeeds
  - [ ] Try creating year with 366+ days - succeeds
- **Effort**: 1 hour
- **Reference**: DATABASE_SCHEMA.md line 245
- **Status**: 🟠 NOT STARTED

---

### HP-005: Performance Monitoring Missing
- **Issue**: No SLA validation - don't know if we meet performance targets
- **Implement**:
  - [ ] Add timing middleware `/Middleware/TimingMiddleware.cs`
  - [ ] Log request duration
  - [ ] Alert if > SLA threshold
  - [ ] Add to Program.cs: `app.UseMiddleware<TimingMiddleware>();`
  - [ ] Target SLAs:
    - Page load: < 1 second
    - API endpoint: < 100ms
    - Conflict detection: < 500ms
    - PDF generation: < 2 seconds
- **Effort**: 1 day
- **Status**: 🟠 NOT STARTED

---

## 🟡 MEDIUM PRIORITY (v1.1)

### MP-001: Overlapping Academic Year Prevention
- **Type**: Business Rule Validation
- **Effort**: 2 hours
- **Reference**: FEATURES.md

### MP-002: Color-Coded Workload UI
- **Files**: `Pages/Admin/Teachers/Index.cshtml`
- **Add**: CSS classes for Green/Orange/Red status
- **Effort**: 4 hours

### MP-003: Exception Handling Improvements
- **Issue**: Generic try-catch blocks
- **Refactor**: Add specific exception types
- **Effort**: 1 day

### MP-004: Structured Logging Framework
- **Add**: Serilog or similar
- **Effort**: 1 day

### MP-005: CORS and Rate Limiting
- **Add**: API security middleware
- **Effort**: 1 day

---

## 📋 IMPLEMENTATION CHECKLIST

### Week 1: Critical Fixes
- [ ] **Day 1-2**: PDF Export Integration (CB-001)
- [ ] **Day 2**: Audit Logging Calls (CB-002)
- [ ] **Day 3**: Conflict Feedback UI (CB-003)
- [ ] **Day 4**: Workload Summary (CB-004)
- [ ] **Day 5**: AJAX Endpoint (CB-005)

### Week 2: High Priority + Testing
- [ ] Auto-generation review/completion (HP-001)
- [ ] Pagination implementation (HP-002)
- [ ] Caching layer (HP-003)
- [ ] Year validation (HP-004)
- [ ] Performance monitoring (HP-005)
- [ ] QA Testing & Bug Fixes

### Week 3: UAT & Deployment Prep
- [ ] User Acceptance Testing
- [ ] Fix UAT bugs
- [ ] Backup procedures
- [ ] Production readiness checklist

---

## 📈 SUCCESS CRITERIA

### Feature Completeness
- [ ] 95%+ requirements implemented
- [ ] All critical items: ✅ Pass
- [ ] All high items: ✅ Pass

### Performance
- [ ] Page load: < 1 second
- [ ] API response: < 100ms
- [ ] Conflict detection: < 500ms
- [ ] PDF generation: < 2 seconds

### Quality
- [ ] 100% audit trail coverage
- [ ] All CRUD operations logged
- [ ] No generic exception handlers
- [ ] Structured logging in place

### Testing
- [ ] All critical paths tested
- [ ] UAT sign-off received
- [ ] No P1 bugs remaining

---

**Created**: March 31, 2026  
**Next Review**: After Week 1 implementation
