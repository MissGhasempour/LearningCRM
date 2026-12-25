#region Password Recovery HTTP Endpoints
using LearningCRM.Api.Infrastructure;
using LearningCRM.Application.Authentication.DTOs;
using LearningCRM.Application.Authentication.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LearningCRM.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/auth")]
[EnableRateLimiting("PasswordRecovery")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class PasswordRecoveryController(
    IPasswordRecoveryService passwordRecoveryService,
    IWebHostEnvironment environment) : ControllerBase
{
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!LocalDevelopmentRequest.IsAllowed(environment, HttpContext))
            return NotFound();

        var result = await passwordRecoveryService.ForgotPasswordAsync(request, cancellationToken);
        return ToHttpResult(result);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        if (!LocalDevelopmentRequest.IsAllowed(environment, HttpContext))
            return NotFound();

        var result = await passwordRecoveryService.ResetPasswordAsync(request);
        return ToHttpResult(result);
    }

    private IActionResult ToHttpResult(AuthResult result) =>
        result.Status switch
        {
            AuthStatus.Success => Ok(new { message = result.Message }),
            AuthStatus.InvalidRequest => BadRequest(new { message = result.Message }),
            _ => throw new InvalidOperationException("Unexpected password recovery result.")
        };
}
#endregion
