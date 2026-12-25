#region Identity Password Recovery
using System.Net.Mail;
using System.Text;
using LearningCRM.Application.Authentication.DTOs;
using LearningCRM.Application.Authentication.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace LearningCRM.Infrastructure.Authentication;

public sealed class IdentityPasswordRecoveryService(
    UserManager<IdentityUser> userManager,
    ILogger<IdentityPasswordRecoveryService> logger) : IPasswordRecoveryService
{
    public async Task<AuthResult> ForgotPasswordAsync(ForgotPasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user?.Email is { } email)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var encoded = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            // Fixed trusted local origin; fragment keeps the token out of HTTP request URLs.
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
                await smtp.SendMailAsync(message, cancellationToken);
            }
            catch (SmtpException)
            {
                logger.LogWarning("Local password recovery email could not be delivered. Check Mailpit.");
            }
        }

        return new(AuthStatus.Success,
            "اگر حساب وجود داشته باشد، لینک بازیابی به ایمیل ارسال می‌شود. در محیط توسعه صندوق Mailpit را بررسی کنید.");
    }

    public async Task<AuthResult> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
            return InvalidLink();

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
            if (result.Errors.Any(error => error.Code == "InvalidToken"))
                return InvalidLink();

            return new(AuthStatus.InvalidRequest,
                string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        var unlocked = user.LockoutEnabled
            ? await userManager.SetLockoutEndDateAsync(user, null)
            : IdentityResult.Success;
        var cleared = await userManager.ResetAccessFailedCountAsync(user);

        if (!unlocked.Succeeded || !cleared.Succeeded)
        {
            logger.LogWarning("Password reset succeeded but account lockout cleanup failed.");
            return new(AuthStatus.Success,
                "رمز عبور تغییر کرد؛ اما رفع قفل حساب انجام نشد. پس از پایان زمان قفل دوباره تلاش کنید.");
        }

        return new(AuthStatus.Success, "رمز عبور تغییر کرد. اکنون می‌توانید وارد شوید.");
    }

    private static AuthResult InvalidLink() => new(AuthStatus.InvalidRequest,
        "لینک بازیابی نامعتبر یا منقضی شده است. دوباره درخواست بدهید.");
}
#endregion
