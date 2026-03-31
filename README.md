# Plannify - Complete Documentation

**Plannify** is an advanced timetable and scheduling management system built with ASP.NET Core 8, Entity Framework Core, and a modern web UI. It provides comprehensive tools for managing academic calendars, resources, and generating optimized timetables while detecting scheduling conflicts.

## 🎉 Latest Updates (March 31, 2026)

### ✅ Phase 3 Validation & Fixes Complete

All critical blockers from the acceptance test audit have been resolved:

- ✅ **CB-002: Audit Logging** - Now fully integrated in Create and Substitutions pages
- ✅ **CB-004: Workload Summary** - TeacherService.GetWorkloadSummaryAsync fully implemented
- ✅ **CB-001: PDF Export** - Verified working in timetable views
- ✅ **CB-003: Conflict Feedback** - Verified showing conflictStatus UI

**Status**: 🟢 **Ready for Staging Deployment**  
**Build**: ✅ SUCCESS (0 errors)

See [QA_VALIDATION_REPORT.md](Plannify.Tests/test-docs/QA_VALIDATION_REPORT.md) for complete validation details.

---

## 📋 Documentation Index

1. **[DESIGN_SYSTEM.md](/docs/DESIGN_SYSTEM.md)** - "The Architectural Ledger" design specification, colors, typography, and component library
2. **[PROJECT_OVERVIEW.md](/docs/PROJECT_OVERVIEW.md)** - High-level project description, features, and objectives
3. **[ARCHITECTURE.md](/docs/ARCHITECTURE.md)** - Clean Architecture design, layer responsibilities, and patterns
4. **[SETUP_AND_BUILD.md](/docs/SETUP_AND_BUILD.md)** - Installation, environment setup, and build instructions
5. **[DATABASE_SCHEMA.md](/docs/DATABASE_SCHEMA.md)** - Database models, relationships, and entity descriptions
6. **[API_DOCUMENTATION.md](/docs/API_DOCUMENTATION.md)** - Service layer contracts, DTOs, and business logic
7. **[UI_COMPONENTS.md](/docs/UI_COMPONENTS.md)** - Razor Pages, layouts, views, and UI structure
8. **[FEATURES.md](/docs/FEATURES.md)** - Detailed feature specifications and use cases
9. **[DEPLOYMENT.md](/docs/DEPLOYMENT.md)** - Production deployment guide
10. **[TROUBLESHOOTING.md](/docs/TROUBLESHOOTING.md)** - Common issues and solutions
11. **[DEVELOPER_GUIDE.md](/docs/DEVELOPER_GUIDE.md)** - Development best practices and conventions
12. **[DOCUMENTATION_SUMMARY.md](/docs/DOCUMENTATION_SUMMARY.md)** - Complete documentation index and statistics

### 📊 QA & Validation Reports
- **[QA_VALIDATION_REPORT.md](Plannify.Tests/test-docs/QA_VALIDATION_REPORT.md)** - Comprehensive validation and fix report
- **[ACCEPTANCE_TEST_AUDIT.md](Plannify.Tests/test-docs/ACCEPTANCE_TEST_AUDIT.md)** - Full audit findings with fix status
- **[PHASE_3_COMPLETION_SUMMARY.md](Plannify.Tests/test-docs/PHASE_3_COMPLETION_SUMMARY.md)** - Summary of all fixes applied
- **[DEPLOYMENT_READINESS_CHECKLIST.md](Plannify.Tests/test-docs/DEPLOYMENT_READINESS_CHECKLIST.md)** - Pre-deployment verification

---

## 🚀 Quick Start

### Prerequisites
- .NET 8 SDK or higher
- Visual Studio 2022 or VS Code with C# extension
- SQLite (included with .NET)

### Installation

```bash
# Clone the repository
git clone <repository-url>
cd Plannify

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

Default admin account:  
- **Email**: admin@plannify.local
- **Role**: Admin

Access the application at: `https://localhost:5001` (or configured HTTPS port)

---

## 📁 Project Structure

```
Plannify/
├── Application/           # Business logic layer (Services, DTOs, Mappings)
│   ├── Common/           # Shared utilities
│   ├── Contracts/        # Interface definitions
│   ├── DTOs/            # Data Transfer Objects
│   ├── Mappings/        # AutoMapper profiles
│   └── Services/        # Service implementations
├── Data/                # Data access layer
│   ├── AppDbContext.cs  # EF Core DbContext
│   └── DbSeeder.cs      # Database initialization
├── Domain/              # Core domain entities
│   ├── Entities/        # Domain models
│   └── ValueObjects/    # Value objects
├── Infrastructure/      # Infrastructure implementations
│   └── Repositories/    # Repository implementations
├── Models/              # Legacy models (being refactored)
├── Pages/               # Razor Pages (UI)
│   ├── Account/        # Authentication pages
│   ├── Admin/          # Admin dashboard and management
│   └── Shared/         # Shared layouts and partials
├── Services/            # Service implementations
│   ├── AuditService.cs
│   ├── ConflictDetector.cs
│   ├── PdfExportService.cs
│   └── SchedulingService.cs
├── Properties/          # Project properties
├── wwwroot/            # Static files (CSS, JS, images)
└── Program.cs          # Application entry point
```

---

## 🏗️ Technology Stack

| Technology | Version | Purpose |
|-----------|---------|---------|
| ASP.NET Core | 8.0 | Web framework |
| Entity Framework Core | 8.0 | ORM |
| SQLite | 3.x | Database |
| Bootstrap | 5.x | UI Framework |
| AutoMapper | 12.0.1 | Object mapping |
| QuestPDF | 2024.6.0 | PDF generation |
| ASP.NET Identity | 8.0 | Authentication |

---

## 🔐 Authentication & Authorization

Plannify uses **ASP.NET Core Identity** with role-based access control:

| Role | Access Level | Permissions |
|------|------|-------------|
| **SuperAdmin** | Master data management | Full CRUD on all master data (Teachers, Departments, Rooms, etc.) |
| **Admin** | Timetable operations | Create/view timetables, manage conflicts, handle substitutions |
| **HOD** | Department head | Create timetables, view department data |
| **Teacher** | Read-only | View assigned timetables and substitutions |

---

## 📊 Key Features

### 1. Master Data Management
- Departments, Academic Years, Semesters
- Teachers, Subjects, Rooms, Class Batches
- Full CRUD with audit logging and foreign key validation

### 2. Timetable Scheduling
- Create and manage timetable slots
- Automatic conflict detection (teacher, room, class)
- Manual conflict resolution
- Support for various slot types (Theory, Lab, Practical, Seminar, Tutorial, Project)

### 3. Conflict Management
- Real-time conflict detection
- Teacher occupancy conflicts
- Room occupancy conflicts
- Class occupancy conflicts
- PDF export of conflict reports

### 4. Substitution Management
- Create and manage teacher substitutions
- Track substitution urgency
- Audit trail for all substitutions

### 5. Reporting & Export
- Generate timetable PDFs (by class and by teacher)
- Export conflict reports
- Comprehensive audit logging

---

## 🔄 Clean Architecture Pattern

Plannify follows Clean Architecture principles:

```
User Interface Layer (Razor Pages)
        ↓
Application Layer (Services, DTOs, Mappings)
        ↓
Domain Layer (Entities, Value Objects)
        ↓
Infrastructure Layer (Repositories, DbContext)
```

Each feature follows a 10-step pattern:
1. Domain Entity with validation
2. Request/Response DTOs
3. Repository Interface
4. Repository Implementation
5. Service Interface
6. Service Implementation
7. AutoMapper Profile
8. Dependency Injection
9. DTOs and Models registration
10. Testing and validation

---

## 📈 Database Overview

The system uses SQLite with the following main entities:

- **Department** - Academic departments
- **Teacher** - Faculty members with workload tracking
- **Room** - Physical spaces for classes
- **Subject** - Academic subjects/courses
- **Academic Year** - Academic periods
- **Semester** - Semester definitions within academic years
- **ClassBatch** - Student class groups
- **TimetableSlot** - Individual time slots in the timetable
- **Substitution** - Teacher substitution records
- **AuditLog** - Audit trail for all changes

---

## 🛠️ Development

### Running Tests
```bash
dotnet test
```

### Building for Release
```bash
dotnet build --configuration Release
```

### Database Migrations
```bash
# Create a new migration
dotnet ef migrations add MigrationName

# Apply migrations
dotnet ef database update
```

---

## 📖 Additional Resources

- See [ARCHITECTURE.md](/docs/ARCHITECTURE.md) for detailed architecture information
- See [DATABASE_SCHEMA.md](/docs/DATABASE_SCHEMA.md) for complete schema documentation
- See [API_DOCUMENTATION.md](/docs/API_DOCUMENTATION.md) for service layer details
- See [FEATURES.md](/docs/FEATURES.md) for comprehensive feature specifications

---

## 📝 License

This project is proprietary. All rights reserved.

---

## 🤝 Support & Contribution

For issues, questions, or contributions, please refer to the troubleshooting guide or contact the development team.

---

**Last Updated**: March 30, 2026 | **Version**: 1.0.0
