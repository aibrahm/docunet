using System.Runtime.InteropServices;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcsFileNet.Server.Services;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// REST API controller for authentication operations.
/// Handles login with Windows credentials (production) or dev bypass (development).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtService _jwtService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IJwtService jwtService, IConfiguration configuration, ILogger<AuthController> logger)
    {
        _jwtService = jwtService;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Authenticates a user and returns a JWT token.
    /// On Windows: validates credentials against Active Directory.
    /// On other platforms: uses dev auth bypass if enabled.
    /// </summary>
    /// <param name="request">Login credentials.</param>
    /// <returns>JWT token and user information.</returns>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status501NotImplemented)]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
    {
        string username;
        string displayName;
        List<string> roles;

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            // Windows: Validate against Active Directory
            if (!ValidateWindowsCredentials(request.Username, request.Password, request.Domain))
            {
                _logger.LogWarning("Failed login attempt for user: {Username}", request.Username);
                return Unauthorized(new { message = "Invalid credentials" });
            }

            username = string.IsNullOrEmpty(request.Domain)
                ? request.Username
                : $"{request.Domain}\\{request.Username}";
            displayName = request.Username; // Could fetch from AD
            roles = GetWindowsRoles(username);
        }
        else
        {
            // Non-Windows (development): Accept any credentials if dev auth enabled
            var useDevAuth = _configuration.GetValue<bool>("Auth:UseDevAuth");
            if (!useDevAuth)
            {
                return StatusCode(501, new { message = "Windows authentication not available on this platform" });
            }

            _logger.LogInformation("Dev auth: Accepting login for user: {Username}", request.Username);
            username = request.Username;
            displayName = $"Dev User ({request.Username})";
            roles = new List<string> { "User", "Admin" }; // Dev gets all roles
        }

        var token = _jwtService.GenerateToken(username, displayName, roles);
        var expirationMinutes = _configuration.GetValue<int>("Jwt:ExpirationMinutes", 480);

        _logger.LogInformation("User {Username} logged in successfully", username);

        return Ok(new LoginResponse(
            Token: token,
            Username: username,
            DisplayName: displayName,
            Roles: roles,
            ExpiresAt: DateTime.UtcNow.AddMinutes(expirationMinutes)
        ));
    }

    /// <summary>
    /// Gets information about the currently authenticated user.
    /// </summary>
    /// <returns>User information from the JWT token.</returns>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<object> GetCurrentUser()
    {
        var username = User.Identity?.Name ?? "Unknown";
        var displayName = User.FindFirst("display_name")?.Value ?? username;
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        return Ok(new { username, displayName, roles });
    }

    /// <summary>
    /// Refreshes the JWT token for the currently authenticated user.
    /// </summary>
    /// <returns>A new JWT token with extended expiration.</returns>
    [HttpPost("refresh")]
    [Authorize]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponse> Refresh()
    {
        var username = User.Identity?.Name ?? "Unknown";
        var displayName = User.FindFirst("display_name")?.Value ?? username;
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        var token = _jwtService.GenerateToken(username, displayName, roles);
        var expirationMinutes = _configuration.GetValue<int>("Jwt:ExpirationMinutes", 480);

        _logger.LogInformation("Token refreshed for user: {Username}", username);

        return Ok(new LoginResponse(
            Token: token,
            Username: username,
            DisplayName: displayName,
            Roles: roles,
            ExpiresAt: DateTime.UtcNow.AddMinutes(expirationMinutes)
        ));
    }

    private bool ValidateWindowsCredentials(string username, string password, string? domain)
    {
        try
        {
            return WindowsCredentialValidator.Validate(username, password, domain);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating Windows credentials for {Username}", username);
            return false;
        }
    }

    private List<string> GetWindowsRoles(string username)
    {
        // Get roles from Windows groups
        // For now, return basic roles - can be extended to read from AD groups
        return new List<string> { "User" };
    }
}
