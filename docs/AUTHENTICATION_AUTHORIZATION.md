# Plannify Authentication & Authorization Guide

## 🔐 Security Overview

Plannify implements enterprise-grade security using **ASP.NET Core Identity** with role-based access control. All sensitive operations are protected and audited.

---

## 🎯 Authentication System

### Framework: ASP.NET Core Identity

**Components**:
- `IdentityUser` - Core user identity
- `IdentityRole` - Role definitions
- `IdentityDbContext` - Identity database
- `UserManager<IdentityUser>` - User management
- `RoleManager<IdentityRole>` - Role management
- `SignInManager<IdentityUser>` - Sign-in operations

### Configuration (Program.cs)

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // Password options
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    
    // Local options
    options.SignIn.RequireConfirmedEmail = false;
    
    // Lockout options
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Session configuration
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Authentication setup
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.AccessDeniedPath = "/Auth/AccessDenied";
    options.LogoutPath = "/Auth/Logout";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});
```

---

## 👥 User Roles & Permissions

### Role Hierarchy

```
SuperAdmin (Highest)
    ├── Full system access
    ├── Master data management
    ├── User management
    └── System configuration
    
Admin
    ├── Timetable management
    ├── Conflict resolution
    ├── Substitution handling
    ├── Report generation
    └── Limited user access
    
HOD (Head of Department)
    ├── Department timetable creation
    ├── Department reports
    ├── Teacher availability
    └── No system configuration
    
Teacher (Lowest)
    ├── View own timetable
    ├── View department timetable
    ├── Request substitutions
    └── View assigned classes
```

### Detailed Permissions Matrix

| Feature | SuperAdmin | Admin | HOD | Teacher |
|---------|-----------|-------|-----|---------|
| **Master Data** | | | | |
| Create/Edit/Delete Teachers | ✅ | ❌ | ❌ | ❌ |
| Create/Edit/Delete Departments | ✅ | ❌ | ❌ | ❌ |
| Create/Edit/Delete Rooms | ✅ | ❌ | ❌ | ❌ |
| Create/Edit/Delete Subjects | ✅ | ❌ | ❌ | ❌ |
| **Academic Calendar** | | | | |
| Create Academic Years | ✅ | ❌ | ❌ | ❌ |
| Create/Edit Semesters | ✅ | ❌ | ❌ | ❌ |
| Activate Years/Semesters | ✅ | ❌ | ❌ | ❌ |
| **Timetable Management** | | | | |
| Create Timetables | ✅ | ✅ | ✅ | ❌ |
| View Timetables | ✅ | ✅ | ✅ | ✅ |
| Edit Timetables | ✅ | ✅ | ✅* | ❌ |
| Delete Timetables | ✅ | ✅ | ❌ | ❌ |
| Auto-generate Slots | ✅ | ✅ | ❌ | ❌ |
| **Conflict Management** | | | | |
| View Conflicts | ✅ | ✅ | ✅ | ✅ |
| Resolve Conflicts | ✅ | ✅ | ✅* | ❌ |
| Export Reports | ✅ | ✅ | ✅ | ❌ |
| **Substitutions** | | | | |
| Create Substitutions | ✅ | ✅ | ✅ | ✅ |
| View Substitutions | ✅ | ✅ | ✅ | ✅ |
| Approve Substitutions | ✅ | ✅ | ✅* | ❌ |
| **Administration** | | | | |
| Manage Users | ✅ | ❌ | ❌ | ❌ |
| Assign Roles | ✅ | ❌ | ❌ | ❌ |
| View Audit Logs | ✅ | ✅ | ❌ | ❌ |
| System Settings | ✅ | ❌ | ❌ | ❌ |

*= Limited to own department only

---

## 🔑 Default Credentials

### Initial Admin Account

```
Email: admin@timegrid.com
Password: Admin@123
Role: SuperAdmin
```

**⚠️ IMPORTANT**: Change this password immediately on first login.

---

## 🔐 Password Policy

### Requirements
- **Minimum Length**: 8 characters
- **Uppercase**: At least 1 (A-Z)
- **Lowercase**: At least 1 (a-z)
- **Numbers**: At least 1 (0-9)
- **Special Characters**: At least 1 (!@#$%^&* etc.)

### Valid Examples
- `SecureP@ss1`
- `Admin@123`
- `Timetable#2024`

### Invalid Examples
- `password` - No uppercase, no numbers, no special chars
- `P@ss1` - Too short (< 8 chars)
- `PASSWORD123` - No special characters

---

## 📝 Login Flow

```
User visits /Auth/Login
        ↓
User enters email & password
        ↓
Credentials validated against Identity database
        ↓
SUCCESS: Create authentication cookie
         Set session timeout (8 hours)
         Set sliding expiration
         Redirect to dashboard or referrer
        ↓
FAIL: Display error message (max 5 attempts)
      After 5 failures: Account locked for 5 minutes
      User advised to contact admin
```

### Login Page Code Example
```html
<form method="post">
    <div class="mb-3">
        <label for="email" class="form-label">Email</label>
        <input type="email" class="form-control" id="email" name="email" required>
    </div>
    <div class="mb-3">
        <label for="password" class="form-label">Password</label>
        <input type="password" class="form-control" id="password" name="password" required>
    </div>
    <div class="mb-3 form-check">
        <input type="checkbox" class="form-check-input" id="rememberMe" name="rememberMe">
        <label class="form-check-label" for="rememberMe">
            Remember me
        </label>
    </div>
    <button type="submit" class="btn btn-primary">Login</button>
</form>
```

---

## 🔓 Logout Flow

```
User clicks Logout
      ↓
Session invalidated
      ↓
Authentication cookie removed
      ↓
User redirected to login page
      ↓
Operation logged in audit trail
```

---

## 🚫 Access Denied Handling

### Scenarios
1. **Unauthorized Access** - User not logged in
   - Redirect to `/Auth/Login`
   - Return to attempted page after login (if not admin-only)

2. **Forbidden Access** - User lacks required role
   - Redirect to `/Auth/AccessDenied`
   - Display message explaining lack of permissions

3. **Resource Access** - User lacks department access
   - Check department affiliation
   - Restrict to own department data

### Access Denied Page
```html
<div class="alert alert-danger">
    <h4>Access Denied</h4>
    <p>You do not have permission to access this resource.</p>
    <p>If you believe this is an error, please contact your administrator.</p>
    <a href="/" class="btn btn-primary">Return to Home</a>
</div>
```

---

## 🔐 Authorization Attributes

### Razor Pages Decoration

```csharp
// Require any role
[Authorize(Roles = "Admin,SuperAdmin")]
public class CreateModel : PageModel
{
    // handler methods
}

// Require specific role
[Authorize(Roles = "SuperAdmin")]
public async Task OnGetAsync() { }

// Custom authorization logic
[Authorize]
public async Task OnPostAsync()
{
    if (User.IsInRole("Admin") || User.IsInRole("SuperAdmin"))
    {
        // Allow action
    }
    else
    {
        // Deny action
    }
}

// Per-handler authorization
public async Task OnGetEditAsync()
{
    if (!User.IsInRole("SuperAdmin"))
    {
        return Forbid();
    }
}
```

---

## 👤 User Context Access

### Getting Current User

```csharp
// In Page Models
public class MyPageModel : PageModel
{
    public string GetCurrentUserId()
    {
        return User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
    }
    
    public string GetCurrentUserEmail()
    {
        return User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
    }
    
    public List<string> GetUserRoles()
    {
        return User.Claims
            .Where(c => c.Type == System.Security.Claims.ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();
    }
    
    public bool HasRole(string role)
    {
        return User.IsInRole(role);
    }
}
```

---

## 🔐 Session Management

### Session Timeout
- **Duration**: 8 hours of inactivity
- **Sliding Expiration**: Resets on each request
- **Cookie HttpOnly**: True (prevents JavaScript access)
- **Cookie Secure**: True (HTTPS only in production)

### Session Loss Scenarios
1. Browser closed (session cookie expires)
2. Inactivity > 8 hours
3. Explicit logout
4. Admin session termination
5. Server restart

### Handling Session Expiration
```html
<div id="sessionWarning" class="alert alert-warning" style="display:none;">
    Your session will expire in 
    <span id="sessionTimeout"></span> minutes.
    <a href="/" class="btn btn-sm btn-primary">Stay Logged In</a>
</div>

<script>
// Warn before session expires (5 minutes remaining)
setTimeout(() => {
    document.getElementById('sessionWarning').style.display = 'block';
}, (8 * 60 - 5) * 60 * 1000);
</script>
```

---

## 🛡️ Security Best Practices

### For Users
1. **Use Strong Passwords**
   - Follow password policy
   - Don't share credentials
   - Change password regularly (every 90 days)

2. **Secure Session**
   - Always logout when finished
   - Don't use public computers
   - Clear browser cache

3. **Report Issues**
   - Report suspected unauthorized access
   - Report forgotten devices
   - Contact admin immediately

### For Administrators
1. **Regular Audits**
   - Review access logs monthly
   - Audit new user accounts
   - Verify role assignments

2. **User Access Control**
   - Remove inactive accounts
   - Revoke unnecessary permissions
   - Segregate duties

3. **System Hardening**
   - Keep .NET Core updated
   - Use HTTPS in production
   - Implement CORS policies
   - Use parameterized queries (already done with EF Core)

---

## 📊 Audit Trail Integration

### Logged Events
- User login (successful/failed)
- User logout
- Role changes
- Master data modifications
- Timetable slot changes
- Conflict resolutions
- Substitution approvals

### Audit Log Fields
```csharp
public class AuditLog
{
    public int Id { get; set; }
    public string Operation { get; set; } = string.Empty; // CREATE, UPDATE, DELETE, LOGIN, etc.
    public string EntityType { get; set; } = string.Empty; // Teacher, TimetableSlot, etc.
    public int EntityId { get; set; }
    public string Details { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
}
```

### Example Audit Log Query
```csharp
// Get all changes made by a user on a specific date
var logs = dbContext.AuditLogs
    .Where(l => l.UserId == userId && l.Timestamp.Date == DateTime.Today)
    .OrderByDescending(l => l.Timestamp)
    .ToList();
```

---

## 🚨 Security Incidents

### Account Lockout
- **Trigger**: 5 failed login attempts
- **Duration**: 5 minutes
- **Action**: User blocked from login during lockout
- **Recovery**: Wait 5 minutes or admin unlock

### Attempted Unauthorized Access
- **Logged**: Yes (with IP address)
- **Alert**: Admin notified
- **Action**: User redirected to AccessDenied page

### Session Hijacking Prevention
- **HttpOnly Cookies**: Yes
- **Secure Flag**: Yes (production)
- **SameSite Policy**: Lax
- **CSRF Protection**: Built-in

---

## 🔄 Role-Based Workflows

### SuperAdmin Onboarding New Admin
```
SuperAdmin
    ↓
    Creates user account (email-based)
    ↓
    Sets temporary password
    ↓
    Assigns "Admin" role
    ↓
    Sends credentials via secure channel
    ↓
    Admin logs in
    ↓
    Prompted to change password
    ✓ Admin account active
```

### Teacher Self-Service Workflows
```
Teacher
    ↓
    Requests substitution
    ↓
    Selects available substitute from filtered list
    ↓
    Admin/HOD approves
    ✓ Substitution active

Teacher
    ↓
    Views own timetable
    ✓ Read-only access
    ↓
    Cannot modify (permission denied)
```

---

## 🔐 Data Protection

### Sensitive Data Handling
- Passwords: Hashed using Identity's default hasher (PBKDF2)
- Personal Info: Stored securely, encrypted in transit
- Audit Logs: Immutable, retained 2+ years
- Backup: Encrypted at rest

---

## 📋 Compliance

### Standards Compliance
- **ASP.NET Core Identity**: Industry standard
- **OWASP**: Follows Top 10 guidelines
- **GDPR**: User data deletion available
- **Audit Trail**: Meets compliance requirements

---

## 🆘 Troubleshooting

### Lockout Recovery
1. Contact system administrator
2. Provide user email and reason
3. Admin executes:
   ```csharp
   var user = await userManager.FindByEmailAsync(email);
   await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow);
   ```
4. User receives notification
5. Can login after 5 minutes even during lockout period

### Password Reset
```
User clicks "Forgot Password"
        ↓
Enters email address
        ↓
Email sent with reset link (24-hour expiry)
        ↓
User clicks link
        ↓
Sets new password
        ✓ Password updated
```

### Access Denied Troubleshooting
1. Confirm user email
2. Check assigned role
3. Verify role permissions
4. Verify department assignment
5. Contact admin if error persists

---

**Last Updated**: March 30, 2026  
**Version**: 1.0.0  
**Authentication Framework**: ASP.NET Core Identity 8.0  
**Status**: Production Ready
