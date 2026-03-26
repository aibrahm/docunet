using System.ComponentModel.DataAnnotations;

namespace EcsFileNet.Shared.DTOs;

/// <summary>
/// Request model for user login.
/// </summary>
/// <param name="Username">The username for authentication.</param>
/// <param name="Password">The password for authentication.</param>
/// <param name="Domain">Optional domain for Windows authentication.</param>
public record LoginRequest(
    [Required, MaxLength(100)] string Username,
    [Required, MaxLength(200)] string Password,
    [MaxLength(100)] string? Domain = null
);
