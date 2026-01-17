namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Configuration options for authentication.
/// Binds to the "Auth" section in appsettings.json.
/// </summary>
public class AuthOptions
{
    /// <summary>
    /// When true, use DevAuthenticationService even on Windows.
    /// When false (default), use WindowsAuthenticationService on Windows.
    /// </summary>
    public bool UseDevAuth { get; set; }

    /// <summary>
    /// Configuration for the mock user in development mode.
    /// </summary>
    public DevUserOptions DevUser { get; set; } = new();
}

/// <summary>
/// Configuration for the development mock user.
/// </summary>
public class DevUserOptions
{
    /// <summary>
    /// Username for the mock user.
    /// </summary>
    public string Username { get; set; } = "dev@ecs.local";

    /// <summary>
    /// Display name for the mock user.
    /// </summary>
    public string DisplayName { get; set; } = "Development User";

    /// <summary>
    /// Roles assigned to the mock user.
    /// </summary>
    public string[] Roles { get; set; } = new[] { "Clerk" };
}
