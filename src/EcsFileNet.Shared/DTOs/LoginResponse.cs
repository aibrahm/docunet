namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Response model for successful login containing the JWT token and user info.
/// </summary>
/// <param name="Token">The JWT bearer token.</param>
/// <param name="Username">The authenticated username.</param>
/// <param name="DisplayName">The user's display name.</param>
/// <param name="Roles">The user's roles.</param>
/// <param name="ExpiresAt">The token expiration time in UTC.</param>
public record LoginResponse(
    string Token,
    string Username,
    string DisplayName,
    IReadOnlyList<string> Roles,
    DateTime ExpiresAt
);
