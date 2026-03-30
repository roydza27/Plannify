# Plannify Setup and Build Guide

## 🚀 Prerequisites

Before you begin, ensure you have the following installed:

### Required Software
- **.NET SDK 8.0+** - [Download](https://dotnet.microsoft.com/download)
- **Git** - [Download](https://git-scm.com/downloads)
- **Visual Studio Code** or **Visual Studio 2022+** - [Download](https://visualstudio.microsoft.com/)

### Optional Tools
- **SQL Server Management Studio** (for advanced database management)
- **Postman** (for API testing)
- **DBeaver** (for database visualization)

---

## 📥 Installation

### Step 1: Clone the Repository

```bash
git clone https://github.com/roydza27/Plannify.git
cd Plannify
```

### Step 2: Restore NuGet Packages

```bash
dotnet restore
```

This downloads all required dependencies specified in `Plannify.csproj`:
- Microsoft.AspNetCore.Identity.EntityFrameworkCore v8.0.0
- Microsoft.EntityFrameworkCore.Sqlite v8.0.0
- QuestPDF v2024.6.0
- AutoMapper.Extensions.Microsoft.DependencyInjection v12.0.1

### Step 3: Build the Project

```bash
dotnet build
```

**Expected Output**:
```
Build succeeded. 0 errors, X warnings
Warnings are typically nullable reference type warnings (safe to ignore)
```

### Step 4: Initialize the Database

```bash
dotnet run
```

On first run:
- Database (`timegrid.db`) is automatically created
- Tables are generated from DbContext configuration
- Seed data is inserted (admin user, sample data)
- Application starts on `https://localhost:5001` (or configured port)

---

## 🔐 Default Credentials

After initial setup, login with:

```
Email: admin@timegrid.com
Password: Admin@123
```

⚠️ **Important**: Change this password immediately after first login!

---

## 📂 Project Structure

```
Plannify/
├── Plannify.sln                    # Solution file
├── Plannify/                       # Main project folder
│   ├── Program.cs                 # Application entry point
│   ├── Plannify.csproj            # Project configuration
│   ├── appsettings.json           # Application settings
│   ├── appsettings.Development.json # Development settings
│   │
│   ├── Application/               # Business logic layer
│   │   ├── Services/              # Service implementations
│   │   ├── Contracts/             # Interface definitions
│   │   ├── DTOs/                  # Data transfer objects
│   │   └── Mappings/              # AutoMapper profiles
│   │
│   ├── Data/                      # Data access configuration
│   │   ├── AppDbContext.cs        # Database context
│   │   └── DbSeeder.cs            # Initial data seeding
│   │
│   ├── Domain/                    # Domain models
│   │   ├── Entities/              # Core business entities
│   │   └── ValueObjects/          # Value objects
│   │
│   ├── Infrastructure/            # Infrastructure layer
│   │   └── Repositories/          # Repository implementations
│   │
│   ├── Models/                    # Legacy models (being refactored)
│   │
│   ├── Pages/                     # Razor Pages (UI)
│   │   ├── Account/               # Authentication pages
│   │   ├── Admin/                 # Admin pages
│   │   ├── Shared/                # Shared layouts
│   │   └── _Layout.cshtml         # Main layout
│   │
│   ├── Services/                  # Legacy services
│   │   ├── AuditService.cs
│   │   ├── ConflictDetector.cs
│   │   ├── PdfExportService.cs
│   │   └── SchedulingService.cs
│   │
│   ├── Properties/                # Project properties
│   │   └── launchSettings.json    # Debug settings
│   │
│   ├── wwwroot/                   # Static files
│   │   ├── css/
│   │   ├── js/
│   │   ├── images/
│   │   └── lib/
│   │
│   └── obj/, bin/                 # Build output (ignore)
│
├── Docs/                          # Documentation (this folder)
└── .git/                          # Git repository
```

---

## ⚙️ Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=timegrid.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "AllowedHosts": "*"
}
```

### appsettings.Development.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft": "Warning"
    }
  }
}
```

### Environment Variables

Set these environment variables for additional configuration:

```bash
# Connection string override
DOTNET_DefaultConnection="Data Source=path/to/database.db"

# Logging level
DOTNET_LOGGING__LOGLEVEL__DEFAULT="Debug"

# Environment
ASPNETCORE_ENVIRONMENT="Development"

# HTTPS port
ASPNETCORE_URLS="https://localhost:5001"
```

---

## 🏗️ Building the Project

### Command Line Build

```bash
# Debug build (default)
dotnet build

# Release build (optimized)
dotnet build --configuration Release

# Clean build (remove previous outputs)
dotnet clean
dotnet build

# Verbose build (show all details)
dotnet build --verbosity detailed
```

### Visual Studio Build

1. Open `Plannify.sln` in Visual Studio 2022
2. Select Build → Build Solution (Ctrl+Shift+B)
3. Check Output window for build status

### Build Troubleshooting

**Errors to watch for**:

1. **NuGet Restore Failed**
   ```bash
   # Clear NuGet cache
   dotnet nuget locals all --clear
   # Restore again
   dotnet restore
   ```

2. **Entity Framework Issues**
   ```bash
   # Install EF Tools if needed
   dotnet tool install --global dotnet-ef
   # Create migration
   dotnet ef migrations add InitialCreate
   # Apply migration
   dotnet ef database update
   ```

3. **Namespace Collisions**
   - Use fully-qualified names: `Plannify.Models.Teacher`
   - Check using statements are correct

---

## ▶️ Running the Application

### Development Mode

```bash
dotnet run
```

**Output**:
```
Available at:
  https://localhost:5001
  https://localhost:5001 (HTTPS)
```

### Specific Port

```bash
dotnet run --urls="https://localhost:5002"
```

### Watch Mode (Auto-reload)

```bash
dotnet watch run
```

Any file changes automatically trigger rebuild and app restart.

### With Logging

```bash
# Enable detailed logging
dotnet run --loglevel=Debug
```

---

## 🗄️ Database Management

### SQLite Database File

```
Location: timegrid.db
Size: ~5-10 MB
Location: bin/Debug/net8.0/timegrid.db (during development)
```

### Backup the Database

```bash
# Copy database file
cp timegrid.db timegrid.backup.db

# Or use SQL command
sqlite3 timegrid.db ".backup timegrid.backup.db"
```

### Reset the Database

```bash
# Delete database file (will recreate on next run)
rm timegrid.db

# Or via code:
# Set ASPIRING_DELETE_DATABASE=true environment variable
# Application will recreate on startup
```

### Database Migrations

```bash
# Create new migration
dotnet ef migrations add MigrationName

# List migrations
dotnet ef migrations list

# Remove latest migration
dotnet ef migrations remove

# Apply pending migrations
dotnet ef database update

# View database schema
sqlite3 timegrid.db ".schema"
```

---

## 🧪 Testing

### Run Tests

```bash
# Run all tests
dotnet test

# Run specific test file
dotnet test ./Plannify.Tests/TimetableTests.cs

# Run with coverage
dotnet test /p:CollectCoverage=true
```

### Test Project Structure

```
Tests/
├── UnitTests/
│   ├── Services/
│   ├── Repositories/
│   └── Models/
├─── IntegrationTests/
│   └── Pages/
└── TestData/
    ├── Fixtures/
    └── Seeds/
```

---

## 📦 Deployment

### Publish for Production

```bash
# Publish to folder
dotnet publish --configuration Release --output ./publish

# This creates self-contained package
ls -la ./publish/
```

### Docker (Optional)

```bash
# Build Docker image
docker build -t plannify:latest .

# Run container
docker run -p 5001:5001 plannify:latest
```

---

## 🔧 Development Tasks

### Common Development Commands

```bash
# Format code
dotnet format

# Lint code
dotnet stateless

# Run specific page
dotnet run --urls="https://localhost:5001/Admin/Teachers"

# View active processes
ps aux | grep dotnet

# Kill running application
kill <process_id>
```

### Quick Start Scripts

Unix/Linux/Mac:
```bash
chmod +x quick-start.sh verify.sh test-generation.sh
./quick-start.sh      # Build and run
./verify.sh          # Build and verify
./test-generation.sh # Run generation tests
```

Windows:
```bash
./quick-start.sh      # Git Bash
```

---

## 🐛 Troubleshooting Build Issues

### Issue: "dotnet command not found"

**Solution**:
```bash
# Install .NET SDK
# Visit https://dotnet.microsoft.com/download
# Or via package manager:
sudo apt-get install dotnet-sdk-8.0  # Linux
brew install dotnet                   # macOS
```

### Issue: "Port 5001 already in use"

**Solution**:
```bash
# Find process using port
lsof -i :5001              # macOS/Linux
netstat -ano | grep :5001  # Windows

# Kill process
kill -9 <process_id>       # macOS/Linux
taskkill /PID <PID> /F     # Windows
```

### Issue: "Database locked"

**Solution**:
1. Stop running application
2. Close all connections
3. Delete `timegrid.db-journal` file
4. Restart application

### Issue: Build Warnings

**Common warnings** (safe to ignore):
- Nullable reference type warnings
- Async void warnings
- Unused variable warnings

**To suppress**:
```xml
<!-- In .csproj file -->
<PropertyGroup>
  <Nullable>disable</Nullable>
  <ImplicitUsings>enable</ImplicitUsings>
</PropertyGroup>
```

---

## 📊 System Requirements

### Minimum
- CPU: 1.2 GHz processor
- RAM: 512 MB
- Disk: 100 MB
- .NET: SDK 8.0+

### Recommended
- CPU: 2+ GHz processor
- RAM: 2 GB+
- Disk: 500 MB SSD
- .NET: SDK 8.0+
- Visual Studio: 2022+

### Production Server
- CPU: 4+ cores
- RAM: 4-8 GB
- Disk: 50 GB SSD
- Database: SQL Server (recommended) or SQLite

---

## 📚 Next Steps

After successful setup:

1. **Explore Admin Panel**: Navigate to `/Admin/Dashboard`
2. **Create Master Data**: Start with departments and teachers
3. **Create Academic Calendar**: Set up academic year and semesters
4. **Generate Timetables**: Create sample timetable slots
5. **Test Conflicts**: Verify conflict detection works
6. **Review Documentation**: Read API and Architecture docs

---

## 🆘 Getting Help

- Check [TROUBLESHOOTING.md](TROUBLESHOOTING.md) for common issues
- Review [DEVELOPER_GUIDE.md](DEVELOPER_GUIDE.md) for development practices
- Consult [API_DOCUMENTATION.md](API_DOCUMENTATION.md) for service layer
- Visit GitHub issues: [Plannify Issues](https://github.com/roydza27/Plannify/issues)

---

**Last Updated**: March 30, 2026  
**Version**: 1.0.0  
**Status**: Production Ready
