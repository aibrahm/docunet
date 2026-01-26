using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Authentication service that uses the server API for login.
/// Implements JWT-based authentication with the API server.
/// </summary>
public class ApiAuthenticationService : IAuthenticationService
{
    private readonly ApiClient _apiClient;
    private LoginResponse? _currentSession;
    private ClaimsPrincipal? _currentUser;

    public ApiAuthenticationService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    /// <summary>
    /// Attempts automatic login for development mode.
    /// Call this during app startup to enable seamless dev experience.
    /// </summary>
    public async Task<bool> TryAutoLoginAsync()
    {
        // Auto-login with dev credentials
        return await LoginAsync("devuser", "devpass");
    }

    /// <inheritdoc />
    public async Task<bool> LoginAsync(string username, string password, string? domain = null)
    {
        try
        {
            var response = await _apiClient.PostAsync<LoginResponse>(
                "api/auth/login",
                new LoginRequest(username, password, domain));

            if (response != null)
            {
                _currentSession = response;
                _apiClient.SetAuthToken(response.Token);

                // Build ClaimsPrincipal from response
                var claims = new List<Claim>
                {
                    new(ClaimTypes.Name, response.Username),
                    new("display_name", response.DisplayName)
                };
                claims.AddRange(response.Roles.Select(r => new Claim(ClaimTypes.Role, r)));

                var identity = new ClaimsIdentity(claims, "jwt");
                _currentUser = new ClaimsPrincipal(identity);

                return true;
            }
            return false;
        }
        catch
        {
            return false;
        }
    }

    /// <inheritdoc />
    public void Logout()
    {
        _currentSession = null;
        _currentUser = null;
        _apiClient.ClearAuthToken();
    }

    /// <inheritdoc />
    public bool IsLoggedIn => _currentSession != null && _currentSession.ExpiresAt > DateTime.UtcNow;

    /// <inheritdoc />
    public ClaimsPrincipal GetCurrentUser()
    {
        return _currentUser ?? new ClaimsPrincipal(new ClaimsIdentity());
    }

    /// <inheritdoc />
    public bool IsInRole(string role)
    {
        return _currentUser?.IsInRole(role) ?? false;
    }

    /// <inheritdoc />
    public string GetUserName()
    {
        return _currentSession?.Username ?? string.Empty;
    }

    /// <inheritdoc />
    public string GetDisplayName()
    {
        return _currentSession?.DisplayName ?? string.Empty;
    }

    /// <inheritdoc />
    public IEnumerable<string> GetRoles()
    {
        return _currentSession?.Roles ?? Array.Empty<string>();
    }
}
