using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace EcsFileNet.Server.Data;

/// <summary>
/// Application user extending ASP.NET Identity.
/// Kept in the Server project to avoid adding Identity dependencies to Shared.
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Friendly display name shown in the UI.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// When the account was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Soft-disable flag — inactive users cannot log in.
    /// </summary>
    public bool IsActive { get; set; } = true;
}
