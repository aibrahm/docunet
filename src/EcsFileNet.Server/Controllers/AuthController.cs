using EcsFileNet.Server.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EcsFileNet.Server.Controllers;

/// <summary>
/// Handles authentication: login (form POST from Blazor login page), logout, and current-user info.
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    /// <summary>
    /// Login via HTML form POST (used by the Blazor static SSR login page).
    /// On success, sets the auth cookie and redirects to "/".
    /// On failure, redirects back to "/login?error=invalid".
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromForm] string username, [FromForm] string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return Redirect("/login?error=invalid");
        }

        var user = await _userManager.FindByNameAsync(username);
        if (user == null || !user.IsActive)
        {
            return Redirect("/login?error=invalid");
        }

        var result = await _signInManager.PasswordSignInAsync(user, password,
            isPersistent: false, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return Redirect("/");
        }

        if (result.IsLockedOut)
        {
            return Redirect("/login?error=locked");
        }

        return Redirect("/login?error=invalid");
    }

    /// <summary>
    /// Logout — clears the auth cookie and redirects to the login page.
    /// Uses GET so it can be triggered by a simple link/anchor tag.
    /// </summary>
    [HttpGet("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return Redirect("/login");
    }

    /// <summary>
    /// Returns current user info (username, displayName, roles) or 401 if not authenticated.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new
        {
            user.UserName,
            user.DisplayName,
            Roles = roles
        });
    }
}
