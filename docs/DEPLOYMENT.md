# Plannify Deployment Guide

## 🚀 Production Deployment

This guide covers deploying Plannify to production environments.

---

## 📋 Pre-Deployment Checklist

### Code Quality
- [ ] All tests passing
- [ ] Code review completed
- [ ] No console.log or debug statements
- [ ] Security scan completed
- [ ] Performance tested under load

### Configuration
- [ ] Environment variables configured
- [ ] Database connection string set
- [ ] HTTPS certificate installed
- [ ] Logging configured
- [ ] Backup strategy in place

### Data
- [ ] Database schema migrated
- [ ] Initial data seeded
- [ ] Backups scheduled
- [ ] Audit logging enabled

---

## 🏗️ Deployment Strategies

### Strategy 1: Standalone Server

**Requirements**:
- Linux/Windows server
- .NET 8 Runtime installed
- SQLite (included) or SQL Server

**Steps**:

```bash
# 1. SSH into server
ssh user@server.com

# 2. Navigate to deployment directory
cd /var/www/plannify

# 3. Download latest release
wget https://github.com/roydza27/Plannify/releases/download/v1.0.0/plannify-1.0.0.zip
unzip plannify-1.0.0.zip

# 4. Install dependencies
dotnet restore

# 5. Build release version
dotnet build --configuration Release

# 6. Run migrations (if needed)
dotnet ef database update --environment Production

# 7. Start application
dotnet run --configuration Release
```

### Strategy 2: Docker Container

**Dockerfile**:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Plannify/Plannify.csproj", "./"]
RUN dotnet restore "Plannify.csproj"
COPY . .
RUN dotnet build "Plannify.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Plannify.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Plannify.dll"]
```

**Build and Run**:
```bash
# Build image
docker build -t plannify:1.0.0 .

# Run container
docker run -d \
  -p 5001:5001 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e ConnectionStrings__DefaultConnection="Data Source=/data/timegrid.db" \
  -v plannify-data:/data \
  --name plannify \
  plannify:1.0.0
```

### Strategy 3: IIS (Windows)

**Prerequisites**:
- Windows Server 2016+
- IIS 10.0+
- .NET Hosting Bundle installed

**Steps**:

1. **Create Application Pool**:
   - Name: PlannifyAppPool
   - .NET Runtime Version: .NET Core
   - Pipeline Mode: Integrated

2. **Publish Application**:
   ```bash
   dotnet publish -c Release -o C:\inetpub\wwwroot\plannify
   ```

3. **Create IIS Site**:
   - Physical Path: `C:\inetpub\wwwroot\plannify`
   - Application Pool: PlannifyAppPool
   - Binding: `plannify.yourdomain.com` (HTTPS)

4. **Configure web.config**:
   ```xml
   <system.webServer>
     <handlers>
       <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" />
     </handlers>
     <aspNetCore processPath="dotnet" arguments=".\Plannify.dll" stderr="true" hostingModel="inprocess" />
   </system.webServer>
   ```

---

## 🔐 Security Configuration

### Environment Variables

```bash
# Set before deployment
export ASPNETCORE_ENVIRONMENT=Production
export ASPNETCORE_URLS=https://0.0.0.0:5001
export ConnectionStrings__DefaultConnection="Data Source=/data/timegrid.db"
export Logging__LogLevel__Default=Warning
```

### HTTPS/SSL Setup

```bash
# Generate self-signed certificate (development only)
dotnet dev-certs https --trust

# Production: Use Let's Encrypt with Certbot
sudo apt-get install certbot
sudo certbot certonly --standalone -d plannify.yourdomain.com

# Configure ASP.NET to use certificate
export ASPNETCORE_Kestrel__Certificates__Default__Path=/etc/letsencrypt/live/plannify.yourdomain.com/fullchain.pem
export ASPNETCORE_Kestrel__Certificates__Default__KeyPath=/etc/letsencrypt/live/plannify.yourdomain.com/privkey.pem
```

### Database Security

```bash
# Secure SQLite file permissions
chmod 600 /data/timegrid.db
chmod 700 /data

# Set owner
sudo chown www-data:www-data /data/timegrid.db
```

---

## 🔄 Database Migration

### Migration Strategy

```bash
# 1. Create backup before migration
sqlite3 timegrid.db ".backup timegrid.backup.db"

# 2. Apply pending migrations
dotnet ef database update --environment Production

# 3. Verify schema
sqlite3 timegrid.db ".schema"

# 4. Test query performance
sqlite3 timegrid.db "SELECT COUNT(*) FROM Teachers;"
```

### Migration from SQLite to SQL Server (Optional)

```bash
# 1. Update appsettings.Production.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=sqlserver.yourdomain.com;Database=Plannify;User Id=sa;Password=YourPassword;Encrypt=true;Connection Timeout=30;"
  }
}

# 2. Change DbContext configuration
// In Program.cs for Production:
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

# 3. Create SQL Server database and apply migrations
dotnet ef database update --environment Production
```

---

## 📊 Performance Tuning

### Database Indexes

```sql
-- Add missing indexes for frequently queried columns
CREATE INDEX idx_timetableslot_semester_day 
    ON TimetableSlots(SemesterId, Day);

CREATE INDEX idx_timetableslot_teacher_time 
    ON TimetableSlots(TeacherId, StartTime, EndTime);

CREATE INDEX idx_substitution_dates 
    ON Substitutions(DateFrom, DateTo);

CREATE INDEX idx_auditlog_timestamp 
    ON AuditLogs(Timestamp DESC);
```

### Caching Strategy

```csharp
// Add distributed caching in production
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = Configuration.GetConnectionString("Redis");
});

// Use in services
public class DepartmentService
{
    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        const string cacheKey = "departments_all";
        
        if (!await _cache.TryGetAsync(cacheKey, out List<DepartmentDto>? cached))
        {
            var departments = await _repository.GetAllAsync();
            await _cache.SetAsync(cacheKey, departments, new() 
            { 
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1) 
            });
            return departments;
        }
        
        return cached!;
    }
}
```

---

## 📈 Monitoring & Logging

### Logging Configuration

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    },
    "Console": {
      "IncludeScopes": true,
      "TimestampFormat": "yyyy-MM-dd HH:mm:ss"
    }
  }
}
```

### Application Insights (Optional)

```csharp
// Add telemetry
builder.Services.AddApplicationInsightsTelemetry();

// Track events
var telemetryClient = new TelemetryClient();
telemetryClient.TrackEvent("TimetableCreated", new Dictionary<string, string>
{
    { "ClassId", classId.ToString() },
    { "SlotCount", slots.Count().ToString() }
});
```

### Health Checks

```csharp
// Add health checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>();

// Expose health endpoint
app.MapHealthChecks("/health");
```

---

## 🔄 Backup Strategy

### Automated Backups

**Linux**:
```bash
#!/bin/bash
# /opt/scripts/backup-plannify.sh

BACKUP_DIR="/backups/plannify"
DB_FILE="/data/timegrid.db"
DATE=$(date +%Y-%m-%d_%H:%M:%S)

# Create backup
cp "$DB_FILE" "$BACKUP_DIR/timegrid_$DATE.db"

# Keep only last 30 days
find "$BACKUP_DIR" -mtime +30 -delete

# Upload to cloud (optional)
# aws s3 cp "$BACKUP_DIR/timegrid_$DATE.db" s3://plannify-backups/
```

**Cron Schedule**:
```bash
# Run backup daily at 2 AM
0 2 * * * /opt/scripts/backup-plannify.sh
```

### Backup Verification

```bash
# Verify backup integrity
sqlite3 /backups/plannify/timegrid_*.db "PRAGMA integrity_check;"

# Test restore
sqlite3 timegrid_test.db ".restore /backups/plannify/timegrid_*.db"
```

---

## 🚨 Disaster Recovery

### Recovery Procedure

```bash
# 1. Stop application
sudo systemctl stop plannify

# 2. Restore database
cp /backups/plannify/timegrid_YYYY-MM-DD.db /data/timegrid.db

# 3. Verify integrity
sqlite3 /data/timegrid.db "PRAGMA integrity_check;"

# 4. Restart application
sudo systemctl start plannify

# 5. Verify connectivity
curl https://plannify.yourdomain.com/health
```

---

## 🔍 Maintenance Tasks

### Regular Maintenance - Weekly

```bash
# Check application status
curl https://plannify.yourdomain.com/health

# Review logs for errors
tail -n 100 /var/log/plannify/application.log | grep ERROR

# Verify backup completion
ls -lrt /backups/plannify/ | tail -n 5
```

### Regular Maintenance - Monthly

```bash
# Optimize database
sqlite3 /data/timegrid.db "VACUUM;"

# Reindex
sqlite3 /data/timegrid.db "REINDEX;"

# Check growth
du -sh /data/timegrid.db

# Archive old audit logs (optional)
# DELETE FROM AuditLogs WHERE Timestamp < DATE('now', '-1 year')
```

### Database Cleanup

```sql
-- Archive old audit logs
CREATE TABLE AuditLogs_Archive AS 
SELECT * FROM AuditLogs 
WHERE Timestamp < DATE('now', '-1 year');

DELETE FROM AuditLogs 
WHERE Timestamp < DATE('now', '-1 year');
```

---

## 📞 Incident Response

### Application Down

1. **Check Status**:
   ```bash
   systemctl status plannify
   journalctl -u plannify -n 50
   ```

2. **Restart Application**:
   ```bash
   systemctl restart plannify
   ```

3. **Check Database**:
   ```bash
   sqlite3 /data/timegrid.db "SELECT COUNT(*) FROM Teachers;"
   ```

4. **Restore if Needed**:
   ```bash
   # Per recovery procedure above
   ```

### High Memory Usage

```bash
# Identify process
ps aux | grep dotnet

# Check memory usage
top -p <PID>

# Restart application
systemctl restart plannify

# Review code for memory leaks
```

### Database Corruption

1. **Verify Corruption**:
   ```bash
   sqlite3 /data/timegrid.db "PRAGMA integrity_check;"
   ```

2. **Restore Backup**:
   ```bash
   cp /backups/plannify/timegrid_latest.db /data/timegrid.db
   ```

3. **Restart Application**:
   ```bash
   systemctl restart plannify
   ```

---

## 📜 Systemd Service File

**`/etc/systemd/system/plannify.service`**:

```ini
[Unit]
Description=Plannify Timetable Management System
After=network.target

[Service]
Type=simple
User=www-data
WorkingDirectory=/opt/plannify
ExecStart=/usr/bin/dotnet /opt/plannify/Plannify.dll
Restart=always
RestartSec=10
StandardOutput=append:/var/log/plannify/application.log
StandardError=append:/var/log/plannify/error.log
Environment="ASPNETCORE_ENVIRONMENT=Production"
Environment="ConnectionStrings__DefaultConnection=Data Source=/data/timegrid.db"

[Install]
WantedBy=multi-user.target
```

**Enable and Start**:
```bash
sudo systemctl daemon-reload
sudo systemctl enable plannify
sudo systemctl start plannify
sudo systemctl status plannify
```

---

## 🔄 Rollback Procedure

```bash
# 1. Stop current version
systemctl stop plannify

# 2. Remove current deployment
rm -rf /opt/plannify/*

# 3. Deploy previous version
tar -xzf /backups/plannify-0.9.0.tar.gz -C /opt/plannify

# 4. Restore database (if needed)
cp /backups/plannify/timegrid_before_upgrade.db /data/timegrid.db

# 5. Start service
systemctl start plannify

# 6. Verify
curl https://plannify.yourdomain.com/health
```

---

## 📊 Performance Baselines

### Expected Performance Metrics

| Metric | Target | Acceptable |
|--------|--------|------------|
| Page Load Time | < 1s | < 2s |
| API Response | < 100ms | < 500ms |
| Timetable Export | < 2s | < 5s |
| Conflict Detection | < 500ms | < 2s |
| Database Query | < 100ms | < 500ms |

### Monitoring Commands

```bash
# Monitor in real-time
watch -n 1 'curl -s https://plannify.yourdomain.com/health | jq'

# Performance stats
time dotnet /opt/plannify/Plannify.dll

# Memory usage over time
while true; do ps aux | grep plannify | grep -v grep; sleep 60; done
```

---

## ✅ Post-Deployment Verification

```bash
# 1. Check application running
curl -I https://plannify.yourdomain.com/

# 2. Test login
curl -X POST https://plannify.yourdomain.com/auth/login \
  -d "email=admin@timegrid.com&password=..."

# 3. Verify database connectivity
# Access admin panel and check master data

# 4. Check logs for errors
grep ERROR /var/log/plannify/*.log

# 5. Monitor for 24 hours
# Watch for memory leaks, crashes, etc.
```

---

**Last Updated**: March 30, 2026  
**Version**: 1.0.0  
**Status**: Production Ready
