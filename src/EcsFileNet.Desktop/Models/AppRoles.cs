namespace EcsFileNet.Desktop.Models;

/// <summary>
/// Defines the application role constants used for authorization.
/// </summary>
public static class AppRoles
{
    /// <summary>
    /// Administrator role with full access to all features.
    /// </summary>
    public const string Admin = "Admin";

    /// <summary>
    /// Manager role with elevated permissions.
    /// </summary>
    public const string Manager = "Manager";

    /// <summary>
    /// Clerk role with basic document access permissions.
    /// </summary>
    public const string Clerk = "Clerk";

    /// <summary>
    /// Array containing all defined application roles.
    /// </summary>
    public static readonly string[] All = { Admin, Manager, Clerk };
}
