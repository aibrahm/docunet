namespace EcsFileNet.Server.Services;

/// <summary>
/// Service for generating and validating JWT tokens.
/// </summary>
public interface IJwtService
{
    /// <summary>
    /// Generates a JWT token for the specified user.
    /// </summary>
    /// <param name="username">The username to include in the token.</param>
    /// <param name="displayName">The display name to include in the token.</param>
    /// <param name="roles">The roles to include in the token.</param>
    /// <returns>A signed JWT token string.</returns>
    string GenerateToken(string username, string displayName, IEnumerable<string> roles);

    /// <summary>
    /// Validates a JWT token.
    /// </summary>
    /// <param name="token">The token to validate.</param>
    /// <returns>True if the token is valid, false otherwise.</returns>
    bool ValidateToken(string token);
}
