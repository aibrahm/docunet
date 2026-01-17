using System.Collections.Generic;
using System.Security.Claims;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service interface for authentication operations.
/// Provides access to the current user's identity and role information.
/// </summary>
public interface IAuthenticationService
{
    /// <summary>
    /// Gets the current authenticated user as a ClaimsPrincipal.
    /// </summary>
    /// <returns>The current user's ClaimsPrincipal.</returns>
    ClaimsPrincipal GetCurrentUser();

    /// <summary>
    /// Checks if the current user is in the specified role.
    /// </summary>
    /// <param name="role">The role to check.</param>
    /// <returns>True if the user is in the role; otherwise, false.</returns>
    bool IsInRole(string role);

    /// <summary>
    /// Gets the username of the current user (e.g., DOMAIN\username or username@domain).
    /// </summary>
    /// <returns>The username string.</returns>
    string GetUserName();

    /// <summary>
    /// Gets the display name of the current user for UI presentation.
    /// </summary>
    /// <returns>The display name string.</returns>
    string GetDisplayName();

    /// <summary>
    /// Gets all roles the current user belongs to.
    /// </summary>
    /// <returns>An enumerable of role names.</returns>
    IEnumerable<string> GetRoles();
}
