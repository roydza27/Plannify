# Plannify Troubleshooting Guide

## 🆘 Common Issues and Solutions

This guide provides solutions to frequently encountered issues and troubleshooting steps.

---

## 🔴 Critical Issues

### Issue: Application Won't Start

**Symptoms**:
- Application crashes on startup
- Exception logs shown
- "Unable to connect to database"

**Troubleshooting Steps**:

```bash
# Step 1: Check .NET version
dotnet --version
# Should be 8.0 or higher

# Step 2: Clean build
dotnet clean
dotnet build

# Step 3: Check database file
ls -la bin/Debug/net8.0/timegrid.db

# Step 4: Delete and recreate database
rm timegrid.db
dotnet run  # Recreates database

# Step 5: Check logs
# Look for error messages in console output
```

**Common Root Causes**:
- Database file corrupted → Delete and recreate
- .NET version mismatch → Install correct version
- NuGet packages missing → `dotnet restore`
- Port already in use → Change port in `launchSettings.json`

---

### Issue: Database Connection Failed

**Error Message**:
```
"Unable to open database file 'timegrid.db'"
SqliteException: SQLite database file locked or corrupted
```

**Solutions**:

1. **Database File Locked**:
   ```bash
   # Stop all application instances
   pkill -f "dotnet run"
   pkill -f "dotnet watch"
   
   # Remove lock files
   rm timegrid.db-journal
   rm timegrid.db-wal
   
   # Restart application
   dotnet run
   ```

2. **Database Corrupted**:
   ```bash
   # Backup existing database
   mv timegrid.db timegrid.db.corrupted
   
   # Application will recreate on next run
   dotnet run
   ```

3. **Permission Issues**:
   ```bash
   # Set read/write permissions
   chmod 666 timegrid.db
   chmod 644 timegrid.db-journal
   ```

---

### Issue: Port 5001 Already in Use

**Error Message**:
```
error: Unable to bind to http://127.0.0.1:5000/ on the IPv6 loopback interface: 'Address already in use'.
```

**Solutions**:

**macOS/Linux**:
```bash
# Find process using port
lsof -i :5001

# Kill process
kill -9 <PID>

# Or use different port
dotnet run --urls="https://localhost:5002"
```

**Windows**:
```bash
# Find process using port
netstat -ano | grep :5001

# Kill process
taskkill /PID <PID> /F

# Or use different port
dotnet run --urls="https://localhost:5002"
```

---

## ⚠️ Build Issues

### Issue: Build Failed - NuGet Packages Not Found

**Error Message**:
```
error: Unable to find package 'QuestPDF' version '2024.6.0'
```

**Solutions**:

```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore packages
dotnet restore

# Check nuget.config
cat nuget.config

# If needed, manually install specific package
dotnet add package QuestPDF --version 2024.6.0
```

---

### Issue: Build Failed - Namespace Collision

**Error Message**:
```
error CS0260: Missing partial modifier on declaration of type 'Teacher'
error CS0104: 'Teacher' is an ambiguous reference
```

**Solutions**:

This occurs when `Plannify.Pages.Admin.Teachers` namespace conflicts with `Plannify.Models.Teacher` type.

```csharp
// WRONG
var teacher = new Teacher();

// CORRECT - Use fully qualified name
var teacher = new Plannify.Models.Teacher();

// OR - Use explicit using
using Plannify.Models;
var teacher = new Teacher();
```

**Check all using statements** in affected files.

---

### Issue: Compilation Warnings (Nullable References)

**Example Warning**:
```
warning CS8618: 'Teacher.Name' is uninitialized. Consider initializing the field or property as nullable.
```

**This is safe to ignore**, but to suppress:

```csharp
// Option 1: Initialize with default value
public string Name { get; set; } = string.Empty;

// Option 2: Make property nullable
public string? Name { get; set; }

// Option 3: Suppress in project file
// .csproj: <Nullable>disable</Nullable>
```

---

## 🔐 Authentication Issues

### Issue: Cannot Login

**Symptoms**:
- Login page shows but credentials rejected
- "Invalid email or password"
- Account locked after attempts

**Troubleshooting**:

```bash
# Check default admin exists
# Email: admin@timegrid.com
# Password: Admin@123

# If account locked (5 failed attempts):
# Wait 5 minutes or
# Delete database and recreate:
rm timegrid.db
dotnet run

# Check Identity tables in database
sqlite3 timegrid.db
> SELECT * FROM AspNetUsers;
> SELECT * FROM AspNetUserRoles;

# Manually reset admin password (if needed):
# Run SQL commands in DbSeeder or manually
```

---

### Issue: Session Expires Too Quickly

**Symptom**: Logged out after 2-3 minutes of activity

**Check Configuration** in `Program.cs`:

```csharp
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);  // Should be 8 hours
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;  // Important: Must be true
});
```

If session expires too quickly:
1. Verify `SlidingExpiration = true`
2. Check browser cookie settings
3. Increase `IdleTimeout` if needed
4. Clear browser cookies and retry

---

## 📊 Data Issues

### Issue: Master Data Not Showing

**Symptoms**:
- Departments/Teachers page shows empty list
- Previously created data disappeared
- "No records found"

**Solutions**:

```bash
# Check database has seed data
sqlite3 timegrid.db
> SELECT COUNT(*) FROM Departments;
> SELECT * FROM Departments LIMIT 5;

# If empty, run DbSeeder manually:
# 1. Delete timegrid.db
# 2. Run application (auto-seeds)

# Or verify data exists in correct table:
> .tables                    # List all tables
> .schema Departments        # Show schema
```

---

### Issue: Circular Reference in Related Entities

**Error Message**:
```
JsonException: A possible object cycle was detected in a 'System.Text.Json' serializer which is not supported.
```

**Solution**: Use AutoMapper DTOs instead of direct entities

```csharp
// WRONG - Causes circular references
return new JsonResult(teacher);  // teacher.Department.Teachers.Department...

// CORRECT - Use DTO
var dto = _mapper.Map<TeacherDto>(teacher);
return new JsonResult(dto);
```

---

## 🎨 UI/Frontend Issues

### Issue: Styles Not Loading (CSS Missing)

**Symptoms**:
- Web page shows unstyled

 HTML
- Bootstrap classes not applied
- No colors or formatting

**Solutions**:

```bash
# Check wwwroot folder exists
ls -la wwwroot/

# Check bootstrap files
ls -la wwwroot/lib/bootstrap/

# If missing, install via libman
dotnet tool install -g Microsoft.Web.LibraryManager.Cli
libman install bootstrap

# Check layout references correct paths
# In _Layout.cshtml:
<link rel="stylesheet" href="~/lib/bootstrap/css/bootstrap.min.css" />

# Ensure StaticFiles middleware enabled in Program.cs:
# app.UseStaticFiles();
```

---

### Issue: Modal Dialogs Not Appearing

**Symptom**: Click button but modal doesn't show

```html
<!-- Check Bootstrap is loaded -->
<script src="~/lib/bootstrap/js/bootstrap.bundle.min.js"></script>

<!-- Check jQuery (if needed) -->
<script src="~/lib/jquery/jquery.min.js"></script>

<!-- Modal markup -->
<div class="modal fade" id="myModal" tabindex="-1">
    <div class="modal-dialog">
        <div class="modal-content">
            ...
        </div>
    </div>
</div>

<!-- JavaScript -->
<script>
var modal = new bootstrap.Modal(document.getElementById('myModal'));
modal.show();
</script>
```

---

## 📝 Timetable Scheduling Issues

### Issue: Slots Not Saving

**Symptoms**:
- Create slot form submits but data doesn't save
- Slot list doesn't update
- No error message shown

**Troubleshooting**:

```bash
# Check form validation
# Ensure all required fields filled:
# - Day: selected
# - Time: valid times
# - ClassBatch: selected
# - Semester: selected

# Check browser console for JavaScript errors
# Press F12 → Console tab

# Check application logs for exceptions
# Look for 500 errors

# Verify slots in database
sqlite3 timegrid.db
> SELECT COUNT(*) FROM TimetableSlots;
> SELECT * FROM TimetableSlots LIMIT 5;
```

---

### Issue: Conflict Detection Not Working

**Symptom**: Conflicting slots allowed to be created

**Troubleshooting**:

```bash
# Verify ConflictDetector service registered
# Check Program.cs has:
# builder.Services.AddScoped<IConflictDetectorService, ConflictDetector>();

# Check conflict detector logic
# In Create.cshtml.cs:
var hasConflict = await _conflictDetector.HasTeacherConflictAsync(...);
// Should return true for conflicts

# Manually test for conflict
sqlite3 timegrid.db
> SELECT * FROM TimetableSlots 
  WHERE TeacherId = 5 AND Day = 'Monday' 
  AND START TIME='10:00' AND EndTime='11:00';
```

---

## 🔄 Performance Issues

### Issue: Timetable Loading Slowly

**Symptoms**:
- Page takes 5+ seconds to load
- Browser spinning loading indicator
- "Page unresponsive" message

**Solutions**:

```bash
# 1. Check database indexes
sqlite3 timegrid.db

> EXPLAIN QUERY PLAN SELECT * FROM TimetableSlots 
  WHERE SemesterId = 1 AND Day = 'Monday';

# 2. Add missing indexes
> CREATE INDEX idx_semester_day 
  ON TimetableSlots(SemesterId, Day);

# 3. Profile query performance
# Use browser DevTools → Network tab
# Check response time from server

# 4. Optimize EF Core query
// WRONG - Loads all related entities
var slots = _context.TimetableSlots
    .Include(s => s.Teacher)
    .Include(s => s.Subject)
    .Include(s => s.Room)
    .ToList();

// CORRECT - Use projection, select only needed columns
var slots = _context.TimetableSlots
    .Where(s => s.SemesterId == semesterId)
    .Select(s => new TimetableSlotDto { ... })
    .ToList();
```

---

### Issue: Memory Usage Growing

**Symptom**: Application becomes slower over time, memory keeps increasing

**Solutions**:

```bash
# 1. Check for EF Core context not disposed
// WRONG
var teacher = dbContext.Teachers.FirstOrDefault();

// CORRECT - Use using statement
using (var scope = _serviceProvider.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var teacher = dbContext.Teachers.FirstOrDefault();
} // Context disposed here

# 2. Disable lazy loading if not needed
// In Program.cs:
options.UseLazyLoadingProxies(false);

# 3. Monitor with .NET diagnostics
dotnet-trace collect --duration 30 -o trace.nettrace
```

---

## 📋 Export/Report Issues

### Issue: PDF Export Fails

**Error Message**:
```
QuestPDFException: Community license not valid
FileNotFound: QuestPDF library missing
```

**Solutions**:

```csharp
// Check license is set in Program.cs
QuestPDF.Settings.License = LicenseType.Community;

// Verify package installed
dotnet list package  // Should show QuestPDF v2024.6.0+

// Check PDF generation code
try
{
    var pdf = Document.Create(container =>
    {
        // Build PDF
    })
    .GeneratePdf();
}
catch (Exception ex)
{
    _logger.LogError($"PDF generation failed: {ex.Message}");
}
```

---

### Issue: PDF Not Downloading

**Symptom**: Click export but nothing happens or page shows binary content

**Solution**:

```csharp
// Correct response type
public async Task<IActionResult> ExportToPdf(int id)
{
    var pdf = await _service.GeneratePdfAsync(id);
    
    return File(
        pdf, 
        "application/pdf",
        $"timetable_{id}.pdf"  // Filename
    );
}
```

In Razor:
```html
<!-- Correct link -->
<a href="/api/export/pdf/5" class="btn btn-primary" download>
    Download PDF
</a>
```

---

## 🔍 Debugging Tips

### Enable Detailed Logging

```csharp
// In Program.cs
builder.Logging.SetMinimumLevel(LogLevel.Debug);

// Or via configuration
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.EntityFrameworkCore": "Debug"
    }
  }
}
```

### Use Debug Console

```csharp
// Add debug points
[HttpGet]
public async Task<IActionResult> OnGetAsync()
{
    System.Diagnostics.Debugger.Break();  // Stops here
    // Step through code
    return Page();
}
```

### Watch Database Changes

```bash
# Keep database browser open while debugging
sqlite3 timegrid.db ".mode column"
> SELECT * FROM TimetableSlots WHERE Id = 5;
```

---

## 📞 Getting Additional Help

If issues persist:

1. **Check Documentation**: Review relevant .md file in Docs/
2. **Search GitHub Issues**: https://github.com/roydza27/Plannify/issues
3. **Review Logs**: Check application console output and logs
4. **Database Check**: Verify data integrity in SQLite
5. **Contact Support**: Email development team

---

**Last Updated**: March 30, 2026  
**Version**: 1.0.0  
**Status**: Production Ready
