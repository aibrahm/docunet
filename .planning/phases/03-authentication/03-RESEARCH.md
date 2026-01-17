# Phase 3: Authentication - Research

**Researched:** 2026-01-16
**Domain:** Windows authentication in cross-platform .NET desktop app
**Confidence:** HIGH

<research_summary>
## Summary

Researched Windows authentication patterns for a cross-platform Avalonia desktop app (developed on Mac, deployed on Windows). The key challenge is that `WindowsIdentity` is Windows-only and throws `PlatformNotSupportedException` on Mac/Linux.

The standard approach is an **abstraction layer**: define an `IAuthenticationService` interface that returns `ClaimsPrincipal`, then implement platform-specific versions:
- `WindowsAuthenticationService` - uses `WindowsIdentity.GetCurrent()` on Windows
- `DevAuthenticationService` - returns mock user with configurable roles for Mac development

This pattern cleanly separates Windows-specific code while maintaining testability and development flexibility.

**Primary recommendation:** Use interface-based auth service with ClaimsPrincipal/ClaimsIdentity. Platform check via `RuntimeInformation.IsOSPlatform()`. Configure mock user via appsettings.Development.json.
</research_summary>

<standard_stack>
## Standard Stack

### Core
| Class/Namespace | Version | Purpose | Why Standard |
|-----------------|---------|---------|--------------|
| System.Security.Claims.ClaimsPrincipal | .NET 8 | Cross-platform identity abstraction | Built-in, implements IPrincipal |
| System.Security.Claims.ClaimsIdentity | .NET 8 | Identity with claims collection | Built-in, supports role claims |
| System.Security.Principal.WindowsIdentity | .NET 8 | Windows user identity | Built-in Windows auth |
| System.Runtime.InteropServices.RuntimeInformation | .NET 8 | Platform detection | Standard cross-platform check |

### Supporting
| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| Microsoft.Extensions.DependencyInjection | 8.0.x | Service registration | Already using for DI |
| Microsoft.Extensions.Configuration | 8.0.x | Dev user configuration | Already using for config |

### No External Libraries Needed

Windows authentication and claims-based identity are fully supported by .NET built-in classes. No NuGet packages required for auth itself.

**Key namespaces:**
```csharp
using System.Security.Claims;
using System.Security.Principal;
using System.Runtime.InteropServices;
```
</standard_stack>

<architecture_patterns>
## Architecture Patterns

### Recommended Project Structure
```
src/EcsFileNet.Desktop/
├── Services/
│   ├── IAuthenticationService.cs     # Interface
│   ├── WindowsAuthenticationService.cs  # Windows implementation
│   └── DevAuthenticationService.cs   # Development mock
├── Models/
│   └── AppUser.cs                    # User DTO with role info
└── appsettings.Development.json      # Dev user config
```

### Pattern 1: Authentication Service Interface
**What:** Abstract auth behind an interface returning ClaimsPrincipal
**When to use:** Always - enables platform-specific implementations
**Example:**
```csharp
// IAuthenticationService.cs
public interface IAuthenticationService
{
    ClaimsPrincipal GetCurrentUser();
    bool IsInRole(string role);
    string GetUserName();
    string GetDisplayName();
}
```

### Pattern 2: Windows Implementation
**What:** Use WindowsIdentity.GetCurrent() wrapped in platform check
**When to use:** Production on Windows
**Example:**
```csharp
// WindowsAuthenticationService.cs
public class WindowsAuthenticationService : IAuthenticationService
{
    private readonly ClaimsPrincipal _currentUser;

    public WindowsAuthenticationService()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            throw new PlatformNotSupportedException("Windows authentication requires Windows OS");

        using var windowsIdentity = WindowsIdentity.GetCurrent();
        _currentUser = new WindowsPrincipal(windowsIdentity);
    }

    public ClaimsPrincipal GetCurrentUser() => _currentUser;

    public bool IsInRole(string role) => _currentUser.IsInRole(role);

    public string GetUserName() => _currentUser.Identity?.Name ?? "Unknown";
}
```

### Pattern 3: Development Mock Implementation
**What:** Return configurable mock user for Mac development
**When to use:** Development environment on non-Windows
**Example:**
```csharp
// DevAuthenticationService.cs
public class DevAuthenticationService : IAuthenticationService
{
    private readonly ClaimsPrincipal _mockUser;

    public DevAuthenticationService(IConfiguration config)
    {
        var devUser = config.GetSection("DevUser");
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, devUser["Username"] ?? "dev@local"),
            new Claim(ClaimTypes.GivenName, devUser["DisplayName"] ?? "Developer"),
        };

        // Add role claims
        var roles = devUser.GetSection("Roles").Get<string[]>() ?? new[] { "Clerk" };
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var identity = new ClaimsIdentity(claims, "DevAuth");
        _mockUser = new ClaimsPrincipal(identity);
    }

    public ClaimsPrincipal GetCurrentUser() => _mockUser;
    public bool IsInRole(string role) => _mockUser.IsInRole(role);
}
```

### Pattern 4: DI Registration with Platform Check
**What:** Register correct implementation based on platform
**When to use:** App startup
**Example:**
```csharp
// In App.axaml.cs ConfigureServices()
if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) &&
    !configuration.GetValue<bool>("UseDevAuth"))
{
    services.AddSingleton<IAuthenticationService, WindowsAuthenticationService>();
}
else
{
    services.AddSingleton<IAuthenticationService, DevAuthenticationService>();
}
```

### Pattern 5: Configuration-Based Dev User
**What:** Define mock user in appsettings.Development.json
**When to use:** Development environment
**Example:**
```json
// appsettings.Development.json
{
  "UseDevAuth": true,
  "DevUser": {
    "Username": "dev@ecs.local",
    "DisplayName": "Development User",
    "Roles": ["Admin", "Manager", "Clerk"]
  }
}
```

### Anti-Patterns to Avoid
- **Direct WindowsIdentity usage in ViewModels:** Always go through IAuthenticationService
- **Checking platform everywhere:** Centralize in DI registration
- **Hardcoded dev users:** Use configuration for flexibility
- **Missing AuthenticationType in ClaimsIdentity:** Causes IsAuthenticated to be false
</architecture_patterns>

<dont_hand_roll>
## Don't Hand-Roll

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| Role checking | Custom role list comparison | ClaimsPrincipal.IsInRole() | Built-in, handles claim types correctly |
| Identity abstraction | Custom user class | ClaimsPrincipal/ClaimsIdentity | Standard .NET pattern, integrates with framework |
| Windows user info | P/Invoke to Win32 APIs | WindowsIdentity class | Handles tokens, groups, impersonation |
| Group enumeration | Manual AD queries | WindowsIdentity.Groups | Returns all groups including nested |
| Platform detection | Environment variables | RuntimeInformation.IsOSPlatform() | Reliable, compile-time hints available |

**Key insight:** .NET's claims-based identity system is mature and well-designed. WindowsIdentity inherits from ClaimsIdentity, so Windows groups automatically become claims. The built-in classes handle edge cases (nested groups, domain trusts, etc.) that are easy to miss in custom code.
</dont_hand_roll>

<common_pitfalls>
## Common Pitfalls

### Pitfall 1: WindowsIdentity on Non-Windows
**What goes wrong:** `PlatformNotSupportedException` crashes app on Mac/Linux
**Why it happens:** WindowsIdentity is Windows-only, not cross-platform
**How to avoid:** Always wrap in `RuntimeInformation.IsOSPlatform(OSPlatform.Windows)` check
**Warning signs:** App works on Windows, crashes immediately on Mac with cryptic error

### Pitfall 2: ClaimsIdentity IsAuthenticated is False
**What goes wrong:** User appears unauthenticated even with valid claims
**Why it happens:** ClaimsIdentity default constructor sets IsAuthenticated = false
**How to avoid:** Always pass authenticationType to constructor: `new ClaimsIdentity(claims, "AuthType")`
**Warning signs:** `identity.IsAuthenticated` returns false, authorization fails

### Pitfall 3: WindowsIdentity Not Disposed
**What goes wrong:** Token handles leak, eventual resource exhaustion
**Why it happens:** WindowsIdentity implements IDisposable but often not disposed
**How to avoid:** Use `using` statement or cache the identity at startup
**Warning signs:** Handle count increases over time in Process Explorer

### Pitfall 4: Wrong Role Claim Type
**What goes wrong:** IsInRole() returns false even though user has the role
**Why it happens:** ClaimsIdentity has configurable roleClaimType, default is ClaimTypes.Role
**How to avoid:** Use `ClaimTypes.Role` when adding role claims, or configure roleClaimType in constructor
**Warning signs:** Claims list shows role, but IsInRole("Admin") returns false

### Pitfall 5: Hardcoded Admin Check
**What goes wrong:** Different behavior between dev (bypass) and prod (real auth)
**Why it happens:** Using `#if DEBUG` for role checks instead of abstracting auth
**How to avoid:** Always use IAuthenticationService.IsInRole(), configure dev roles to match prod
**Warning signs:** Features work in dev but fail in prod, or vice versa
</common_pitfalls>

<code_examples>
## Code Examples

### IAuthenticationService Interface
```csharp
// Source: Research synthesis - standard .NET pattern
namespace EcsFileNet.Desktop.Services;

public interface IAuthenticationService
{
    /// <summary>
    /// Gets the current authenticated user as ClaimsPrincipal.
    /// </summary>
    ClaimsPrincipal GetCurrentUser();

    /// <summary>
    /// Checks if current user is in specified role.
    /// </summary>
    bool IsInRole(string role);

    /// <summary>
    /// Gets the username (e.g., DOMAIN\username or username@domain).
    /// </summary>
    string GetUserName();

    /// <summary>
    /// Gets display name for UI.
    /// </summary>
    string GetDisplayName();

    /// <summary>
    /// Gets all roles the user belongs to.
    /// </summary>
    IEnumerable<string> GetRoles();
}
```

### Role Constants
```csharp
// Source: Project requirements
namespace EcsFileNet.Desktop.Models;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Clerk = "Clerk";

    public static readonly string[] All = { Admin, Manager, Clerk };
}
```

### Platform Check Pattern
```csharp
// Source: Microsoft Learn - RuntimeInformation
using System.Runtime.InteropServices;

// Compile-time platform check (for conditional compilation)
#if WINDOWS
    // Windows-only code
#endif

// Runtime platform check (for DI registration)
if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
{
    // Use Windows implementation
}
else
{
    // Use cross-platform/mock implementation
}
```

### WindowsIdentity Basic Usage
```csharp
// Source: Microsoft Learn - WindowsIdentity
using System.Security.Principal;

// Get current Windows user (Windows only!)
using WindowsIdentity identity = WindowsIdentity.GetCurrent();

string name = identity.Name;                    // DOMAIN\username
bool isAuthenticated = identity.IsAuthenticated; // Should be true
bool isSystem = identity.IsSystem;              // False for normal users

// Get groups (returns SIDs, need to translate for names)
foreach (var group in identity.Groups)
{
    try
    {
        var ntAccount = group.Translate(typeof(NTAccount));
        Console.WriteLine(ntAccount.Value);     // DOMAIN\GroupName
    }
    catch { /* Some SIDs can't be translated */ }
}
```

### Creating ClaimsPrincipal with Roles
```csharp
// Source: Microsoft Learn - ClaimsIdentity
using System.Security.Claims;

var claims = new List<Claim>
{
    new Claim(ClaimTypes.Name, "john.doe@company.com"),
    new Claim(ClaimTypes.GivenName, "John Doe"),
    new Claim(ClaimTypes.Role, "Admin"),      // Role claim
    new Claim(ClaimTypes.Role, "Manager"),    // Can have multiple roles
};

// IMPORTANT: Must provide authenticationType for IsAuthenticated to be true
var identity = new ClaimsIdentity(claims, authenticationType: "WindowsAuth");
var principal = new ClaimsPrincipal(identity);

// Now these work correctly:
bool isAuth = principal.Identity.IsAuthenticated;  // true
bool isAdmin = principal.IsInRole("Admin");        // true
```
</code_examples>

<sota_updates>
## State of the Art (2025-2026)

| Old Approach | Current Approach | When Changed | Impact |
|--------------|------------------|--------------|--------|
| Thread.CurrentPrincipal | DI-injected IAuthenticationService | .NET Core+ | Better testability, explicit dependencies |
| WindowsPrincipal directly | ClaimsPrincipal abstraction | .NET Core | Cross-platform compatible code |
| Manual role checks | Claims-based authorization | ASP.NET Core | Consistent pattern across .NET |
| #if DEBUG for dev bypass | Configuration-based | Modern patterns | More flexible, production-like dev |

**New patterns to consider:**
- **IAuthorizationService:** ASP.NET Core pattern, but overkill for desktop RBAC
- **Policy-based authorization:** Useful if rules become complex later

**Still valid approaches:**
- WindowsIdentity.GetCurrent() - still the standard for Windows auth
- ClaimsPrincipal/ClaimsIdentity - core identity abstraction, unchanged
- WindowsPrincipal - inherits ClaimsPrincipal, adds Windows-specific features
</sota_updates>

<open_questions>
## Open Questions

1. **Windows Group to Role Mapping**
   - What we know: WindowsIdentity.Groups returns all AD groups user belongs to
   - What's unclear: How to map specific AD groups to app roles (Admin/Manager/Clerk)
   - Recommendation: Add configuration mapping AD group names to app roles, implement in WindowsAuthenticationService

2. **Service Account vs Interactive User**
   - What we know: WindowsIdentity works for interactive desktop users
   - What's unclear: If app ever runs as service, auth behavior changes
   - Recommendation: Current scope is desktop only, defer service consideration

3. **Domain Controller Availability**
   - What we know: WindowsIdentity works offline for cached credentials
   - What's unclear: Behavior when user's groups change while disconnected
   - Recommendation: Groups cached at login, acceptable for this use case
</open_questions>

<sources>
## Sources

### Primary (HIGH confidence)
- [Microsoft Learn - WindowsIdentity Class](https://learn.microsoft.com/en-us/dotnet/api/system.security.principal.windowsidentity?view=net-8.0) - API reference, platform support
- [Microsoft Learn - ClaimsPrincipal Class](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimsprincipal?view=net-8.0) - Claims-based identity
- [GitHub dotnet/runtime #16842](https://github.com/dotnet/runtime/issues/16842) - WindowsIdentity cross-platform limitations
- [GitHub dotnet/standard #1279](https://github.com/dotnet/standard/issues/1279) - PlatformNotSupportedException confirmation

### Secondary (MEDIUM confidence)
- [Avalonia GitHub Discussion #13039](https://github.com/AvaloniaUI/Avalonia/discussions/13039) - Cross-platform auth patterns for Avalonia
- [DevExpress Blog - DI in WPF MVVM](https://community.devexpress.com/blogs/wpf/archive/2022/02/07/dependency-injection-in-a-wpf-mvvm-application.aspx) - Service pattern for desktop apps
- [Seeley Coder - Windows Auth in .NET Core](https://www.seeleycoder.com/blog/expanding-windows-authentication-net-core/) - Role expansion patterns

### Tertiary (LOW confidence - validated during implementation)
- Community patterns for dev bypass - synthesized from multiple sources, verify approach works
</sources>

<metadata>
## Metadata

**Research scope:**
- Core technology: Windows authentication in .NET 8
- Ecosystem: ClaimsPrincipal, WindowsIdentity, DI patterns
- Patterns: Interface abstraction, platform-specific implementations, dev bypass
- Pitfalls: Cross-platform exceptions, claims configuration, disposal

**Confidence breakdown:**
- Standard stack: HIGH - built-in .NET classes, well documented
- Architecture: HIGH - standard DI/interface patterns
- Pitfalls: HIGH - documented in GitHub issues, MS docs
- Code examples: HIGH - from official Microsoft documentation

**Research date:** 2026-01-16
**Valid until:** 2026-02-16 (30 days - mature, stable APIs)
</metadata>

---

*Phase: 03-authentication*
*Research completed: 2026-01-16*
*Ready for planning: yes*
