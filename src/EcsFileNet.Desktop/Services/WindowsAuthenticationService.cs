using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;
using EcsFileNet.Desktop.Models;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Authentication service implementation that uses Windows integrated authentication.
/// This service is only supported on Windows platforms.
/// </summary>
public class WindowsAuthenticationService : IAuthenticationService
{
    private readonly ClaimsPrincipal _currentUser;

    /// <summary>
    /// Initializes a new instance of the WindowsAuthenticationService.
    /// </summary>
    /// <exception cref="PlatformNotSupportedException">
    /// Thrown when this service is instantiated on a non-Windows platform.
    /// </exception>
    public WindowsAuthenticationService()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            throw new PlatformNotSupportedException(
                "Windows authentication requires Windows OS. Use DevAuthenticationService for development on non-Windows platforms.");
        }

        // Get the current Windows identity and create a WindowsPrincipal
        // Note: We cache the principal and do NOT dispose the WindowsIdentity
        // since we need it for the lifetime of the application
        var windowsIdentity = WindowsIdentity.GetCurrent();
        _currentUser = new WindowsPrincipal(windowsIdentity);
    }

    /// <inheritdoc />
    /// <remarks>Windows authentication uses the current Windows identity, login is always true.</remarks>
    public Task<bool> LoginAsync(string username, string password, string? domain = null)
    {
        // Windows authentication uses the current Windows identity automatically
        // This method is provided for interface compatibility
        return Task.FromResult(true);
    }

    /// <inheritdoc />
    /// <remarks>Windows authentication cannot be logged out within the application.</remarks>
    public void Logout()
    {
        // Windows authentication cannot be "logged out" - the user is always the Windows user
        // This method is provided for interface compatibility
    }

    /// <inheritdoc />
    public bool IsLoggedIn => _currentUser.Identity?.IsAuthenticated ?? false;

    /// <inheritdoc />
    public ClaimsPrincipal GetCurrentUser() => _currentUser;

    /// <inheritdoc />
    public bool IsInRole(string role) => _currentUser.IsInRole(role);

    /// <inheritdoc />
    public string GetUserName() => _currentUser.Identity?.Name ?? "Unknown";

    /// <inheritdoc />
    public string GetDisplayName()
    {
        var name = _currentUser.Identity?.Name;
        if (string.IsNullOrEmpty(name))
        {
            return "Unknown";
        }

        // Extract the part after the backslash (DOMAIN\username -> username)
        var backslashIndex = name.LastIndexOf('\\');
        return backslashIndex >= 0 && backslashIndex < name.Length - 1
            ? name[(backslashIndex + 1)..]
            : name;
    }

    /// <inheritdoc />
    public IEnumerable<string> GetRoles()
    {
        return AppRoles.All.Where(role => _currentUser.IsInRole(role));
    }
}
