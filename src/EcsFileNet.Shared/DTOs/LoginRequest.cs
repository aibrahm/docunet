namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request model for user login.
/// </summary>
/// <param name="Username">The username for authentication.</param>
/// <param name="Password">The password for authentication.</param>
/// <param name="Domain">Optional domain for Windows authentication.</param>
public record LoginRequest(
    string Username,
    string Password,
    string? Domain = null
);
