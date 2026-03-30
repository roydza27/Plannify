using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using Plannify.Data;
using Plannify.Services;
using Plannify.Application.Contracts;
using Plannify.Application.Services;
using Plannify.Application.Mappings;
using Plannify.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ============ CLEAN ARCHITECTURE SETUP ============

// QuestPDF
QuestPDF.Settings.License = LicenseType.Community;

// DB
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// Repositories
builder.Services.AddScoped<ITeacherRepository, TeacherRepository>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<ISemesterRepository, SemesterRepository>();
builder.Services.AddScoped<IClassBatchRepository, ClassBatchRepository>();
builder.Services.AddScoped<IAcademicYearRepository, AcademicYearRepository>();
builder.Services.AddScoped<ITimetableSlotRepository, TimetableSlotRepository>();
builder.Services.AddScoped<ITimetableRepository, TimetableRepository>();
builder.Services.AddScoped<ISubstitutionRepository, SubstitutionRepository>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

// Services
builder.Services.AddScoped<ITeacherService, TeacherService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<ISemesterService, SemesterService>();
builder.Services.AddScoped<IClassBatchService, ClassBatchService>();
builder.Services.AddScoped<IAcademicYearService, AcademicYearService>();
builder.Services.AddScoped<ITimetableSlotService, TimetableSlotService>();
builder.Services.AddScoped<ITimetableService, TimetableService>();
builder.Services.AddScoped<ISubstitutionService, SubstitutionService>();

// Infra services
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<IConflictDetectorService, ConflictDetector>();
builder.Services.AddScoped<PdfExportService>();
builder.Services.AddScoped<ISchedulingService, SchedulingService>();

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
    typeof(TimetableMappingProfile),
    typeof(SubstitutionMappingProfile)
);

// builder.Services.AddAuthentication(...)
// builder.Services.AddAuthorizationBuilder()

// Razor
builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();

// ================================================

var app = builder.Build();

// DB init
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
    await DbSeeder.SeedAsync(scope.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// app.UseAuthentication();
// app.UseAuthorization();

app.MapRazorPages();

app.Run();