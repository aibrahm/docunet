using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using EcsFileNet.Desktop.Models;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Authentication service implementation for development environments.
/// Provides a configurable mock user loaded from application configuration.
/// </summary>
public class DevAuthenticationService : IAuthenticationService
{
    private readonly ClaimsPrincipal _mockUser;
    private readonly List<string> _roles;
    private bool _isLoggedIn;

    /// <summary>
    /// Initializes a new instance of the DevAuthenticationService.
    /// Reads mock user configuration from the "Auth:DevUser" section of appsettings.
    /// </summary>
    /// <param name="configuration">The application configuration.</param>
    public DevAuthenticationService(IConfiguration configuration)
    {
        var devUserSection = configuration.GetSection("Auth:DevUser");

        // Read configuration values with defaults
        var username = devUserSection["Username"] ?? "dev@ecs.local";
        var displayName = devUserSection["DisplayName"] ?? "Development User";

        // Get roles from config, default to Clerk if not specified
        var configuredRoles = devUserSection.GetSection("Roles").Get<string[]>();
        _roles = configuredRoles?.ToList() ?? new List<string> { AppRoles.Clerk };

        // Build claims list
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.GivenName, displayName)
        };

        // Add role claims for each configured role
        foreach (var role in _roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        // CRITICAL: Must pass authenticationType for IsAuthenticated to return true
        var identity = new ClaimsIdentity(claims, authenticationType: "DevAuth");
        _mockUser = new ClaimsPrincipal(identity);

        // Auto-login in dev mode
        _isLoggedIn = true;
    }

    /// <inheritdoc />
    /// <remarks>DevAuth always returns true since it uses a mock user.</remarks>
    public Task<bool> LoginAsync(string username, string password, string? domain = null)
    {
        _isLoggedIn = true;
        return Task.FromResult(true);
    }

    /// <inheritdoc />
    /// <remarks>DevAuth logout clears the logged-in state.</remarks>
    public void Logout()
    {
        _isLoggedIn = false;
    }

    /// <inheritdoc />
    public bool IsLoggedIn => _isLoggedIn;

    /// <inheritdoc />
    public ClaimsPrincipal GetCurrentUser() => _mockUser;

    /// <inheritdoc />
    public bool IsInRole(string role) => _mockUser.IsInRole(role);

    /// <inheritdoc />
    public string GetUserName()
    {
        return _mockUser.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown";
    }

    /// <inheritdoc />
    public string GetDisplayName()
    {
        return _mockUser.FindFirst(ClaimTypes.GivenName)?.Value ?? "Unknown";
    }

    /// <inheritdoc />
    public IEnumerable<string> GetRoles()
    {
        return _mockUser.FindAll(ClaimTypes.Role).Select(c => c.Value);
    }
}
