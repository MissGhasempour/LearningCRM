using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;

namespace LearningCRM.Api.Controllers;

#region PasswordRecovery
[ApiController]
[AllowAnonymous]
[Route("api/auth")]
[EnableRateLimiting("PasswordRecovery")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class PasswordRecoveryController(
    UserManager<IdentityUser> userManager,
    IWebHostEnvironment environment,
    ILogger<PasswordRecoveryController> logger) : ControllerBase
{
    // Mailpit captures test messages locally. This implementation is NOT a public email service.
    private bool IsLocalDevelopment() => environment.IsDevelopment() &&
        HttpContext.Connection.RemoteIpAddress is { } address &&
        IPAddress.IsLoopback(address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address);

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
    {
        if (!IsLocalDevelopment()) return NotFound();

        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user?.Email is { } email)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var encoded = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            // Fixed trusted origin; fragment keeps the token out of HTTP URL logs.
            var link = "http://localhost:5173/reset-password#email=" +
                Uri.EscapeDataString(email) + "&token=" + Uri.EscapeDataString(encoded);

            using var message = new MailMessage("no-reply@crm.example", email)
            {
                Subject = "LearningCRM - Password reset",
                Body = $"Open this link to reset your password (valid for 30 minutes):\n\n{link}\n\nIf you did not request this, ignore this email.",
                BodyEncoding = Encoding.UTF8
            };
            using var smtp = new SmtpClient("127.0.0.1", 1025);
            try
            {
                await smtp.SendMailAsync(message, HttpContext.RequestAborted);
            }
            catch (SmtpException)
            {
                // Do not log email addresses, tokens, or passwords.
                logger.LogWarning("Local password recovery email could not be delivered. Check Mailpit.");
            }
        }
        // Same response for existing and unknown accounts; never return the reset token here.
        return Ok(new { message = "اگر حساب وجود داشته باشد، لینک بازیابی به ایمیل ارسال می‌شود. در محیط توسعه صندوق Mailpit را بررسی کنید." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        if (!IsLocalDevelopment()) return NotFound();
        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null) return InvalidLink();

        string token;
        try
        {
            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Token));
        }
        catch (FormatException) { return InvalidLink(); }
        catch (ArgumentException) { return InvalidLink(); }

        var result = await userManager.ResetPasswordAsync(user, token, request.NewPassword);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code == "InvalidToken")) return InvalidLink();
            return BadRequest(new { message = string.Join(" ", result.Errors.Select(e => e.Description)) });
        }

        var unlocked = user.LockoutEnabled
            ? await userManager.SetLockoutEndDateAsync(user, null)
            : IdentityResult.Success;
        var cleared = await userManager.ResetAccessFailedCountAsync(user);
        if (!unlocked.Succeeded || !cleared.Succeeded)
        {
            logger.LogWarning("Password reset succeeded but account lockout cleanup failed.");
            return Ok(new { message = "رمز عبور تغییر کرد؛ اما رفع قفل حساب انجام نشد. پس از پایان زمان قفل دوباره تلاش کنید." });
        }
        return Ok(new { message = "رمز عبور تغییر کرد. اکنون می‌توانید وارد شوید." });
    }

    private BadRequestObjectResult InvalidLink() => BadRequest(new
    {
        message = "لینک بازیابی نامعتبر یا منقضی شده است. دوباره درخواست بدهید."
    });

    public class ForgotPasswordRequest
    {
        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = string.Empty;
    }

    public class ResetPasswordRequest : ForgotPasswordRequest
    {
        [Required, StringLength(4096)]
        public string Token { get; set; } = string.Empty;
        [Required, StringLength(256, MinimumLength = 8)]
        public string NewPassword { get; set; } = string.Empty;
    }
}
#endregion
