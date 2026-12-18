using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LearningCRM.Api.Controllers;

[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AuthController(
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager,
    IWebHostEnvironment environment,
    ILogger<AuthController> logger) : ControllerBase
{
    // Public signup for the local portfolio demo only.
    private bool IsLocalDevelopment() => environment.IsDevelopment() &&
        HttpContext.Connection.RemoteIpAddress is { } address &&
        IPAddress.IsLoopback(address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address);

    #region Register
    [AllowAnonymous]
    [HttpPost("register")]
    [EnableRateLimiting("Registration")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (!IsLocalDevelopment()) return NotFound();

        var email = request.Email.Trim();
        if (!new EmailAddressAttribute().IsValid(email))
            return BadRequest(new { message = "ایمیل نامعتبر است." });

        var user = new IdentityUser { UserName = email, Email = email };
        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                message = string.Join(" ", result.Errors.Select(e => e.Description))
            });
        }

        // Never accept a role from the client.
        var assigned = await userManager.AddToRoleAsync(user, "Agent");
        if (!assigned.Succeeded)
        {
            var deleted = await userManager.DeleteAsync(user);
            if (!deleted.Succeeded)
                logger.LogError("Could not roll back incomplete account creation.");
            return Problem(statusCode: 500, title: "ساخت حساب کامل نشد. با مدیر سیستم تماس بگیرید.");
        }

        // Deliberately do not issue an authentication cookie here.
        return StatusCode(201, new { message = "حساب ساخته شد. اکنون وارد شوید." });
    }
    #endregion

    #region Login
    [AllowAnonymous]
    [HttpPost("login")]
    [EnableRateLimiting("Login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
            return InvalidLogin();

        // Let Identity validate the password and manage the failed-attempt counter.
        var result = await signInManager.PasswordSignInAsync(
            user, request.Password, isPersistent: false, lockoutOnFailure: true);

        if (!result.Succeeded)
            return InvalidLogin();

        return Ok(new { message = "ورود موفق بود." });
    }

    private UnauthorizedObjectResult InvalidLogin() => Unauthorized(new
    {
        message = "ورود ناموفق بود. ایمیل و رمز را بررسی کنید. در صورت قفل موقت حساب، بعداً تلاش کنید یا رمز را بازیابی کنید."
    });
    #endregion

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        return Ok(new { user.Id, user.Email, isAdmin = User.IsInRole("Admin") });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return NoContent();
    }

    public class AuthRequest
    {
        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = string.Empty;
        [Required, StringLength(256)]
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = string.Empty;
        [Required, StringLength(256, MinimumLength = 8)]
        public string Password { get; set; } = string.Empty;
    }
}
