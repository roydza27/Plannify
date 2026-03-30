# Plannify Developer Guide

## 👨‍💻 Development Standards and Best Practices

This guide establishes standards, conventions, and best practices for Plannify development.

---

## 📋 Code Organization & Naming Conventions

### Folder Structure Conventions

```
Plannify/
├── Application/          # Business logic layer (Services, DTOs)
├── Data/                 # Database context and seeding
├── Domain/               # Core domain entities
├── Infrastructure/       # Repositories and data access
├── Models/              # Legacy models (being phased out)
├── Pages/               # Razor Pages (organized by feature)
├── Services/            # Legacy services (being refactored)
└── wwwroot/             # Static assets (CSS, JS, images)
```

### Naming Conventions

**C# Classes**:
- PascalCase: `ClassBatch`, `TimetableSlot`, `ConflictDetector`
- Service classes end with "Service": `TeacherService`
- Repository classes end with "Repository": `TeacherRepository`
- Interfaces start with "I": `ITeacherService`, `ITeacherRepository`

**Properties**:
- PascalCase: `FirstName`, `EmailAddress`, `IsActive`
- Boolean properties start with "Is" or "Has": `IsAvailable`, `HasConflict`

**Methods**:
- PascalCase: `GetTeacherById`, `CreateTimetableSlot`, `DetectConflicts`
- Async methods end with "Async": `CreateAsync`, `GetByIdAsync`

**Variables**:
- camelCase: `teacherId`, `timetableSlot`, `conflictDetected`
- Private fields start with underscore: `_repository`, `_logger`, `_mapper`

**Database Tables**:
- PascalCase, plural: `Teachers`, `TimetableSlots`, `AuditLogs`

---

## 🏗️ Architecture Patterns

### Service Layer Pattern

Every feature follows this structure:

```csharp
// 1. Domain Entity
public class Teacher
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    public static Teacher Create(string name, string email)
    {
        // Validation in factory method
        ValidateName(name);
        ValidateEmail(email);
        return new Teacher { Name = name, Email = email };
    }
}

// 2. DTOs
public class CreateTeacherRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class TeacherDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

// 3. Repository Interface
public interface ITeacherRepository
{
    Task<Teacher?> GetByIdAsync(int id);
    Task<List<Teacher>> GetAllAsync();
    Task CreateAsync(Teacher teacher);
    Task UpdateAsync(Teacher teacher);
    Task DeleteAsync(int id);
}

// 4. Repository Implementation
public class TeacherRepository : ITeacherRepository
{
    private readonly AppDbContext _context;
    
    public TeacherRepository(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<Teacher?> GetByIdAsync(int id)
    {
        return await _context.Teachers.FirstOrDefaultAsync(t => t.Id == id);
    }
    
    public async Task CreateAsync(Teacher teacher)
    {
        _context.Teachers.Add(teacher);
        await _context.SaveChangesAsync();
    }
}

// 5. Service Interface
public interface ITeacherService
{
    Task<Result<TeacherDto>> CreateAsync(CreateTeacherRequest request);
    Task<Result<TeacherDto>> GetByIdAsync(int id);
    Task<Result<List<TeacherDto>>> GetAllAsync();
    Task<Result<Unit>> UpdateAsync(int id, UpdateTeacherRequest request);
    Task<Result<Unit>> DeleteAsync(int id);
}

// 6. Service Implementation
public class TeacherService : ITeacherService
{
    private readonly ITeacherRepository _repository;
    private readonly IMapper _mapper;
    private readonly AuditService _auditService;
    private readonly ILogger<TeacherService> _logger;
    
    public TeacherService(
        ITeacherRepository repository,
        IMapper mapper,
        AuditService auditService,
        ILogger<TeacherService> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _auditService = auditService;
        _logger = logger;
    }
    
    public async Task<Result<TeacherDto>> CreateAsync(CreateTeacherRequest request)
    {
        try
        {
            // Validation
            if (string.IsNullOrWhiteSpace(request.Name))
                return Result<TeacherDto>.Failure("Teacher name is required");
            
            // Domain entity creation
            var teacher = Teacher.Create(request.Name, request.Email);
            
            // Persistence
            await _repository.CreateAsync(teacher);
            
            // Audit logging
            await _auditService.LogAsync(
                "CREATE",
                "Teacher",
                teacher.Id,
                $"Created teacher: {teacher.Name}"
            );
            
            _logger.LogInformation($"Teacher created: {teacher.Id}");
            
            // Response
            return Result<TeacherDto>.Success(
                _mapper.Map<TeacherDto>(teacher)
            );
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating teacher: {ex.Message}");
            return Result<TeacherDto>.Failure($"Error creating teacher: {ex.Message}");
        }
    }
}

// 7. AutoMapper Profile
public class TeacherMappingProfile : Profile
{
    public TeacherMappingProfile()
    {
        CreateMap<Teacher, TeacherDto>();
        CreateMap<CreateTeacherRequest, Teacher>();
        CreateMap<UpdateTeacherRequest, Teacher>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}

// 8. Dependency Injection (Program.cs)
builder.Services.AddScoped<ITeacherRepository, TeacherRepository>();
builder.Services.AddScoped<ITeacherService, TeacherService>();
builder.Services.AddAutoMapper(typeof(TeacherMappingProfile));

// 9. Page Model Usage
public class IndexModel : PageModel
{
    private readonly ITeacherService _service;
    
    public List<TeacherDto> Teachers { get; set; } = new();
    
    public IndexModel(ITeacherService service)
    {
        _service = service;
    }
    
    public async Task OnGetAsync()
    {
        var result = await _service.GetAllAsync();
        if (result.IsSuccess)
        {
            Teachers = result.Value;
        }
        else
        {
            TempData["Error"] = result.Error;
        }
    }
}
```

---

## 📝 Code Style Guidelines

### C# Code Style

**Spacing & Formatting**:
```csharp
// Use 4 spaces for indentation (not tabs)
public class Example
{
    public string Name { get; set; } = string.Empty;
    
    public void Method()
    {
        // Logic here
    }
}

// Blank lines between methods
public void Method1()
{
}

public void Method2()
{
}
```

**Using Statements**:
```csharp
// Group using statements
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Plannify.Application.Contracts;
using Plannify.Application.DTOs;

// Organize: System → Microsoft → Project namespaces
```

**Comments**:
```csharp
// Use XML documentation for public members
/// <summary>
/// Creates a new teacher record.
/// </summary>
/// <param name="request">The teacher creation request</param>
/// <returns>Result containing created teacher or error</returns>
public async Task<Result<TeacherDto>> CreateAsync(CreateTeacherRequest request)
{
    // Use // for explanatory comments
    // Explain WHY, not WHAT (code shows what)
    
    // Good: Explain business logic
    // We exclude inactive teachers to improve performance
    var activeTeachers = teachers.Where(t => t.IsActive);
    
    // Bad: Obvious from code
    // Increment counter (this is obvious)
    // counter++;
}
```

**Error Handling**:
```csharp
// Always handle exceptions meaningfully
try
{
    await _repository.CreateAsync(entity);
}
catch (InvalidOperationException ex)
{
    _logger.LogError($"Database error: {ex.Message}");
    return Result<T>.Failure("Failed to create record");
}
catch (Exception ex)
{
    _logger.LogError($"Unexpected error: {ex.Message}");
    return Result<T>.Failure("An unexpected error occurred");
}
```

**Null Handling** (with nullable reference types enabled):
```csharp
// Enable #nullable enable at top of file
#nullable enable

public class Example
{
    // String cannot be null
    public string Name { get; set; } = string.Empty;
    
    // String can be null
    public string? Description { get; set; }
    
    // Method that returns nullable
    public Teacher? FindById(int id)
    {
        return repository.GetById(id);
    }
    
    // Always check nullable before using
    var teacher = FindById(5);
    if (teacher is not null)
    {
        Console.WriteLine(teacher.Name);
    }
}
```

---

## 🗄️ Database Access Patterns

### Entity Framework Core Best Practices

**Querying**:
```csharp
// ❌ BAD - N+1 query problem
var teachers = _context.Teachers.ToList();  // Load all teachers
foreach (var teacher in teachers)
{
    var count = teacher.TimetableSlots.Count;  // Separate query per teacher
}

// ✅ GOOD - Eager loading
var teachers = _context.Teachers
    .Include(t => t.TimetableSlots)
    .ToList();

// ✅ GOOD - Projection (preferred for performance)
var teachers = _context.Teachers
    .Select(t => new TeacherSummaryDto
    {
        Id = t.Id,
        Name = t.Name,
        SlotCount = t.TimetableSlots.Count
    })
    .ToList();
```

**Filtering**:
```csharp
// ✅ Filter at database level, not in memory
var activeTeachers = _context.Teachers
    .Where(t => t.IsActive)
    .ToList();

// ❌ DON'T filter in memory
var allTeachers = _context.Teachers.ToList();
var activeTeachers = allTeachers.Where(t => t.IsActive).ToList();
```

**Pagination**:
```csharp
public async Task<List<TeacherDto>> GetPagedAsync(int page = 1, int pageSize = 20)
{
    var skip = (page - 1) * pageSize;
    
    return await _context.Teachers
        .Skip(skip)
        .Take(pageSize)
        .Select(t => _mapper.Map<TeacherDto>(t))
        .ToListAsync();
}
```

---

## 🧪 Testing Standards

### Unit Testing Pattern

```csharp
public class TeacherServiceTests
{
    private readonly Mock<ITeacherRepository> _mockRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<AuditService> _mockAuditService;
    private readonly TeacherService _service;
    
    public TeacherServiceTests()
    {
        _mockRepository = new Mock<ITeacherRepository>();
        _mockMapper = new Mock<IMapper>();
        _mockAuditService = new Mock<AuditService>();
        
        _service = new TeacherService(
            _mockRepository.Object,
            _mockMapper.Object,
            _mockAuditService.Object,
            null
        );
    }
    
    [Fact]
    public async Task CreateAsync_WithValidRequest_ReturnsSuccess()
    {
        // Arrange
        var request = new CreateTeacherRequest
        {
            Name = "Dr. Jane",
            Email = "jane@university.edu"
        };
        var teacher = new Teacher { Id = 1, Name = "Dr. Jane" };
        var dto = new TeacherDto { Id = 1, Name = "Dr. Jane" };
        
        _mockRepository
            .Setup(r => r.CreateAsync(It.IsAny<Teacher>()))
            .Returns(Task.CompletedTask);
        
        _mockMapper
            .Setup(m => m.Map<TeacherDto>(It.IsAny<Teacher>()))
            .Returns(dto);
        
        // Act
        var result = await _service.CreateAsync(request);
        
        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Dr. Jane", result.Value?.Name);
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<Teacher>()), Times.Once);
    }
}
```

---

## 🔐 Security Best Practices

### Input Validation

```csharp
// Always validate user input
public async Task<Result<TeacherDto>> CreateAsync(CreateTeacherRequest request)
{
    // Null check
    if (request == null)
        return Result<TeacherDto>.Failure("Request cannot be null");
    
    // String validation
    if (string.IsNullOrWhiteSpace(request.Name))
        return Result<TeacherDto>.Failure("Name is required");
    
    if (request.Name.Length > 200)
        return Result<TeacherDto>.Failure("Name too long");
    
    // Email validation
    try
    {
        var addr = new System.Net.Mail.MailAddress(request.Email);
    }
    catch
    {
        return Result<TeacherDto>.Failure("Invalid email format");
    }
    
    // Proceed...
}
```

### Authorization Checks

```csharp
// In Razor Pages
[Authorize(Roles = "Admin,SuperAdmin")]
public class EditModel : PageModel
{
    // Only admins can access
}

// In Services
public async Task<Result<Unit>> DeleteAsync(int id)
{
    // Optional: Check authorization in service too
    if (!_currentUser.IsAdmin())
        return Result<Unit>.Failure("Only admins can delete teachers");
    
    // Proceed...
}
```

---

## 📊 Performance Guidelines

### Query Optimization

1. **Use Projections**: Select only needed columns
2. **Add Indexes**: Index frequently filtered columns
3. **Lazy Load Carefully**: Only when needed
4. **Pagination**: Always paginate large result sets
5. **Async/Await**: All I/O operations must be async

### Caching Strategy

```csharp
// For static master data that rarely changes
public class DepartmentService
{
    private readonly IMemoryCache _cache;
    private const string CACHE_KEY = "departments_all";
    
    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        if (_cache.TryGetValue(CACHE_KEY, out List<DepartmentDto>? cached))
        {
            return cached!;
        }
        
        var departments = await _repository.GetAllAsync();
        var dtos = _mapper.Map<List<DepartmentDto>>(departments);
        
        // Cache for 1 hour
        _cache.Set(CACHE_KEY, dtos, TimeSpan.FromHours(1));
        
        return dtos;
    }
}
```

---

## 📚 Documentation Standards

### Commit Messages

```
Title (50 chars max)
[Scope] Description of change

body: Longer explanation if needed

feature: Add teacher workload tracking
fix: Correct conflict detection on weekends
refactor: Extract conflict detection logic
docs: Update API documentation
test: Add missing test coverage
```

### Pull Requests

Include:
- Clear description of changes
- Link to related issues
- Testing performed
- Breaking changes (if any)
- Screenshots (if UI changes)

### Code Comments

```csharp
// ✅ Good: Explains WHY
// Teachers can't teach multiple classes simultaneously due to scheduling constraints
if (hasConflict)
{
    return Result<T>.Failure("Teacher has conflicting schedule");
}

// ❌ Bad: Explains WHAT (obvious from code)
// if has conflict
if (hasConflict)
{
    return Result<T>.Failure("Conflict");
}
```

---

## 🚀 Performance Checklist

Before committing code:

- [ ] All queries tested for N+1 problems?
- [ ] Large result sets paginated?
- [ ] Unnecessary includes removed?
- [ ] Indexes added for filtered columns?
- [ ] Async/await used for I/O?
- [ ] Error handling implemented?
- [ ] Logging added for debugging?
- [ ] Unit tests written and passing?
- [ ] Code style validated (dotnet format)?

---

## 📋 Code Review Checklist

When reviewing PRs:

- [ ] Follows naming conventions?
- [ ] Proper error handling?
- [ ] No security vulnerabilities?
- [ ] Database queries optimized?
- [ ] Tests included and passing?
- [ ] Documentation updated?
- [ ] No duplication of existing code?
- [ ] Clean Architecture principles followed?
- [ ] Result<T> pattern used consistently?
- [ ] No hardcoded values or magic numbers?

---

## 🔄 Branching Strategy

```
main branch
  └─ production deployments only
  └─ merge via PR after review

develop branch
  └─ accumulate features for next release
  └─ merge PRs from feature branches

feature branches
  └─ feature/{feature-name}
  └─ hotfix/{issue-number}
  └─ refactor/{component-name}
```

---

## 📖 Additional Resources

- [Clean Architecture in ASP.NET Core](https://github.com/ardalis/CleanArchitecture)
- [Entity Framework Core Best Practices](https://docs.microsoft.com/en-us/ef/core/performance)
- [ASP.NET Core Security](https://docs.microsoft.com/en-us/aspnet/core/security)
- [C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style)

---

**Last Updated**: March 30, 2026  
**Version**: 1.0.0  
**Status**: Production Ready
