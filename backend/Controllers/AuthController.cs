#region Authentication HTTP Endpoints
using LearningCRM.Api.Infrastructure;
using LearningCRM.Application.Authentication.DTOs;
using LearningCRM.Application.Authentication.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LearningCRM.Api.Controllers;

[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AuthController(
    IAuthService authService,
    IWebHostEnvironment environment) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    [EnableRateLimiting("Registration")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (!LocalDevelopmentRequest.IsAllowed(environment, HttpContext))
            return NotFound();

        var result = await authService.RegisterAsync(request);
        return result.Status switch
        {
            AuthStatus.Success => StatusCode(201, new { message = result.Message }),
            AuthStatus.InvalidRequest => BadRequest(new { message = result.Message }),
            AuthStatus.AccountCreationFailed => Problem(statusCode: 500, title: result.Message),
            _ => throw new InvalidOperationException("Unexpected registration result.")
        };
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [EnableRateLimiting("Login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        var result = await authService.LoginAsync(request);
        return result.Status switch
        {
            AuthStatus.Success => Ok(new { message = result.Message }),
            AuthStatus.InvalidCredentials => Unauthorized(new { message = result.Message }),
            _ => throw new InvalidOperationException("Unexpected login result.")
        };
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var user = await authService.GetCurrentUserAsync(User);
        if (user is null) return Unauthorized();
        return Ok(user);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await authService.LogoutAsync();
        return NoContent();
    }
}
#endregion
