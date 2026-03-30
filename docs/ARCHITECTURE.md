# Plannify Architecture Documentation

## 🏗️ Architecture Overview

Plannify follows **Clean Architecture** principles, ensuring separation of concerns, testability, and maintainability. The system is organized into four distinct layers:

```
┌─────────────────────────────────────┐
│   Presentation Layer                │
│   (Razor Pages, UI Components)      │
└─────────────────────────────────────┘
           ↓
┌─────────────────────────────────────┐
│   Application Layer                 │
│   (Services, DTOs, Mappings)        │
└─────────────────────────────────────┘
           ↓
┌─────────────────────────────────────┐
│   Domain Layer                      │
│   (Entities, Value Objects, Rules)  │
└─────────────────────────────────────┘
           ↓
┌─────────────────────────────────────┐
│   Infrastructure Layer              │
│   (Repositories, DbContext)         │
└─────────────────────────────────────┘
```

---

## 📚 Layer Responsibilities

### 1. Domain Layer (`/Domain`)
**Purpose**: Contains business rules and core entities

**Characteristics**:
- No dependencies on other layers
- Pure C# classes with business logic
- Validation logic embedded in entities
- Value objects for complex types

**Key Components**:
- Domain Entities (Teacher, Subject, Department, etc.)
- Value Objects
- Domain Exceptions
- Factory Methods for entity creation

**Example**: 
```csharp
public class TimetableSlot
{
    // Validation in domain entity
    private TimetableSlot(int semesterId, string day, TimeOnly startTime, 
        TimeOnly endTime, int classBatchId, string slotType)
    {
        ValidateSlot(day, startTime, endTime, slotType);
        // ... initialization
    }
    
    private static void ValidateSlot(string day, TimeOnly start, 
        TimeOnly end, string slotType)
    {
        // Domain business rules
    }
}
```

---

### 2. Application Layer (`/Application`)
**Purpose**: Orchestrates domain logic and provides service interfaces

**Characteristics**:
- Depends on Domain layer only
- Contains all business operations
- DTOs for data transfer
- Service interfaces and implementations
- AutoMapper profiles

**Key Components**:

#### a. **Services** (`/Application/Services`)
- Implement business workflows
- Coordinate across multiple entities
- Handle validation before persistence
- Support CRUD and business operations

**Pattern**:
```
IServiceInterface → ServiceImplementation
├── Business Logic
├── Validation
├── Audit Logging
└── Result<T> Pattern
```

#### b. **DTOs** (`/Application/DTOs`)
- Create/Update request DTOs
- Response DTOs for API responses
- Summary DTOs for list views
- Decouples external contracts from domain models

#### c. **Mappings** (`/Application/Mappings`)
- AutoMapper profiles for entity↔DTO conversion
- Custom value resolvers for complex mappings
- Computed properties (e.g., IsUrgent)

#### d. **Contracts** (`/Application/Contracts`)
- Repository interfaces (`ITeacherRepository`, etc.)
- Service interfaces (`ITeacherService`, etc.)
- Defines contracts without implementation

---

### 3. Infrastructure Layer (`/Infrastructure`)
**Purpose**: Implements data access and external service integration

**Characteristics**:
- Implements interfaces from Application layer
- Contains EF Core DbContext
- Repository implementations
- Database migrations and seeding

**Key Components**:

#### a. **AppDbContext** (`/Data/AppDbContext.cs`)
- Inherits from `DbContext`
- Defines all DbSets for entities
- Configures relationships and constraints
- Handles entity type configurations

#### b. **Repositories** (`/Infrastructure/Repositories`)
- Implements repository interfaces
- Provides CRUD operations
- Complex queries for filtering/searching
- Unit of Work pattern support

**Repository Pattern**:
```csharp
public interface ITeacherRepository
{
    Task<Teacher?> GetByIdAsync(int id);
    Task<IEnumerable<Teacher>> GetAllAsync();
    Task CreateAsync(Teacher teacher);
    Task UpdateAsync(Teacher teacher);
    Task DeleteAsync(int id);
    Task<List<Teacher>> GetByDepartmentAsync(int departmentId);
}

public class TeacherRepository : ITeacherRepository
{
    private readonly AppDbContext _context;
    
    public async Task<Teacher?> GetByIdAsync(int id)
    {
        return await _context.Teachers.FirstOrDefaultAsync(t => t.Id == id);
    }
}
```

---

### 4. Presentation Layer (`/Pages`)
**Purpose**: User interface using Razor Pages

**Characteristics**:
- Razor Pages for server-side rendering
- Layout system for consistent UI
- Role-based authorization
- Form binding and validation

**Structure**:
```
Pages/
├── _Layout.cshtml          # Main layout
├── _AuthLayout.cshtml      # Auth pages layout
├── _ViewImports.cshtml     # Global directives
├── _ViewStart.cshtml       # Page initialization
├── Account/                # Authentication pages
│   ├── Login/
│   ├── Logout/
│   ├── ChangePassword/
│   └── AccessDenied/
├── Admin/                  # Admin dashboard
│   ├── Dashboard/
│   ├── Departments/
│   ├── Teachers/
│   ├── Subjects/
│   ├── Rooms/
│   ├── Classes/
│   ├── AcademicYears/
│   └── Timetable/
└── Shared/                 # Shared components
    ├── _Header/
    ├── _Sidebar/
    └── _Footer/
```

---

## 🔄 Feature Implementation Pattern (10-Step Pattern)

Each feature follows a standardized pattern for consistency:

### Step 1: Domain Entity
Create the entity with business logic and validation
```csharp
public class Teacher
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    // ... properties
    
    // Factory method
    public static Teacher Create(string name, string email, int departmentId)
    {
        Validate(name, email);
        return new Teacher { Name = name, Email = email, DepartmentId = departmentId };
    }
    
    // Domain methods
    public void UpdateDetails(string name, string email)
    {
        Validate(name, email);
        Name = name;
        Email = email;
    }
}
```

### Step 2: DTOs
Create request/response objects
```csharp
public class CreateTeacherRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
}

public class TeacherDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
```

### Step 3: Repository Interface
Define data access contract
```csharp
public interface ITeacherRepository
{
    Task<Teacher?> GetByIdAsync(int id);
    Task<List<Teacher>> GetAllAsync();
    Task<List<Teacher>> GetByDepartmentAsync(int departmentId);
    Task CreateAsync(Teacher teacher);
    Task UpdateAsync(Teacher teacher);
    Task DeleteAsync(int id);
}
```

### Step 4: Repository Implementation
Implement data access logic
```csharp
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
```

### Step 5: Service Interface
Define business logic contract
```csharp
public interface ITeacherService
{
    Task<Result<TeacherDto>> CreateAsync(CreateTeacherRequest request);
    Task<Result<TeacherDto>> GetByIdAsync(int id);
    Task<Result<List<TeacherDto>>> GetAllAsync();
    Task<Result<Unit>> UpdateAsync(int id, UpdateTeacherRequest request);
    Task<Result<Unit>> DeleteAsync(int id);
}
```

### Step 6: Service Implementation
Implement business logic
```csharp
public class TeacherService : ITeacherService
{
    private readonly ITeacherRepository _repository;
    private readonly IMapper _mapper;
    private readonly AuditService _auditService;
    
    public async Task<Result<TeacherDto>> CreateAsync(CreateTeacherRequest request)
    {
        try
        {
            var teacher = Teacher.Create(request.Name, request.Email, request.DepartmentId);
            await _repository.CreateAsync(teacher);
            await _auditService.LogAsync("CREATE", "Teacher", teacher.Id, $"Created teacher: {teacher.Name}");
            return Result<TeacherDto>.Success(_mapper.Map<TeacherDto>(teacher));
        }
        catch (DomainException ex)
        {
            return Result<TeacherDto>.Failure(ex.Message);
        }
    }
}
```

### Step 7: AutoMapper Profile
Define entity↔DTO mappings
```csharp
public class TeacherMappingProfile : Profile
{
    public TeacherMappingProfile()
    {
        CreateMap<Teacher, TeacherDto>();
        CreateMap<CreateTeacherRequest, Teacher>();
        CreateMap<Teacher, TeacherSummaryDto>()
            .ForMember(dest => dest.WorkloadPercentage, 
                opt => opt.MapFrom(src => CalculateWorkload(src)));
    }
}
```

### Step 8: Dependency Injection
Register services in Program.cs
```csharp
builder.Services.AddScoped<ITeacherRepository, TeacherRepository>();
builder.Services.AddScoped<ITeacherService, TeacherService>();
builder.Services.AddAutoMapper(typeof(TeacherMappingProfile));
```

### Step 9: Page Model
Use services in Razor Pages
```csharp
public class IndexModel : PageModel
{
    private readonly ITeacherService _service;
    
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
    }
}
```

### Step 10: Testing & Validation
Test all layers comprehensively

---

## 🔌 Cross-Cutting Concerns

### 1. Audit Logging
```csharp
public class AuditService
{
    public async Task LogAsync(string operation, string entityType, 
        int entityId, string details, string? userId = null)
    {
        var auditLog = new AuditLog
        {
            Operation = operation,
            EntityType = entityType,
            EntityId = entityId,
            Details = details,
            Timestamp = DateTime.UtcNow,
            UserId = userId ?? GetCurrentUser()
        };
        await _repository.AddAsync(auditLog);
    }
}
```

### 2. Conflict Detection
```csharp
public interface IConflictDetectorService
{
    Task<bool> HasTeacherConflictAsync(int teacherId, TimeOnly startTime, 
        TimeOnly endTime, string day, int? excludeSlotId = null);
    Task<bool> HasRoomConflictAsync(int roomId, TimeOnly startTime, 
        TimeOnly endTime, string day, int? excludeSlotId = null);
    Task<bool> HasClassConflictAsync(int classBatchId, TimeOnly startTime, 
        TimeOnly endTime, string day, int? excludeSlotId = null);
}
```

### 3. Result Pattern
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

---

## 🔐 Dependency Injection Container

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
builder.Services.AddScoped<ISubstitutionService, SubstitutionService>();

// Infrastructure Services
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<IConflictDetectorService, ConflictDetector>();
builder.Services.AddScoped<PdfExportService>();

// AutoMapper
builder.Services.AddAutoMapper(
    typeof(TeacherMappingProfile),
    typeof(DepartmentMappingProfile),
    // ... other profiles
);
```

---

## 📊 Data Flow

### Creating a Timetable Slot - Complete Flow

1. **User Input** (Razor Page)
   ```
   User fills form → Form submission → Page Handler
   ```

2. **Page Handler** (Presentation Layer)
   ```csharp
   public async Task<IActionResult> OnPostAsync(CreateTimetableSlotRequest request)
   {
       var result = await _service.CreateAsync(request);
       return result.IsSuccess ? RedirectToPage() : Page();
   }
   ```

3. **Service Layer** (Application Layer)
   ```csharp
   public async Task<Result<TimetableSlotDto>> CreateAsync(CreateTimetableSlotRequest request)
   {
       // Validate using conflict detector
       if (await _conflictDetector.HasConflictAsync(...))
           return Result<TimetableSlotDto>.Failure("Conflict detected");
       
       // Create domain entity
       var slot = TimetableSlot.Create(...);
       
       // Persist via repository
       await _repository.CreateAsync(slot);
       
       // Audit log
       await _auditService.LogAsync("CREATE", "TimetableSlot", slot.Id, "...");
       
       return Result<TimetableSlotDto>.Success(mapper.Map<TimetableSlotDto>(slot));
   }
   ```

4. **Repository Layer** (Infrastructure Layer)
   ```csharp
   public async Task CreateAsync(TimetableSlot slot)
   {
       _context.TimetableSlots.Add(slot);
       await _context.SaveChangesAsync();
   }
   ```

5. **Database** (Data Persistence)
   ```
   INSERT INTO TimetableSlots (...) VALUES (...)
   ```

---

## 🔄 Deployment Architecture

```
┌─────────────────┐
│    Client       │
│   Browser       │
└────────┬────────┘
         │ HTTPS
         ↓
┌─────────────────────────┐
│   Plannify Application  │
│   (ASP.NET Core)        │
│   - Razor Pages         │
│   - Services            │
│   - Repositories        │
└────────┬────────────────┘
         │ EF Core
         ↓
┌─────────────────────────┐
│   SQLite Database       │
│   timegrid.db           │
└─────────────────────────┘
```

---

## 📈 Scalability Considerations

1. **Database**
   - Use connection pooling
   - Add indexes on frequently queried columns
   - Consider moving to SQL Server for large deployments

2. **Application**
   - Implement caching for static data
   - Use LazyLoadingProxies for related entities
   - Async/await for I/O operations

3. **Performance**
   - Query optimization with projections
   - Pagination for large result sets
   - Background job processing

---

## ✅ Architecture Compliance

- ✅ **Separation of Concerns** - Each layer has single responsibility
- ✅ **Dependency Inversion** - Depend on abstractions, not concrete types
- ✅ **Open/Closed Principle** - Easy to extend, hard to modify
- ✅ **Testability** - Service layer can be tested without UI/DB
- ✅ **Maintainability** - Clear structure and naming conventions

---

**Last Updated**: March 30, 2026  
**Version**: 1.0.0  
**Status**: Production Ready
