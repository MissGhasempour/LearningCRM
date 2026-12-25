#region ASP.NET Core Identity Authentication
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using LearningCRM.Application.Authentication.DTOs;
using LearningCRM.Application.Authentication.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace LearningCRM.Infrastructure.Authentication;

public sealed class IdentityAuthService(
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager,
    ILogger<IdentityAuthService> logger) : IAuthService
{
    public async Task<AuthResult> RegisterAsync(RegisterRequest request)
    {
        var email = request.Email.Trim();
        if (!new EmailAddressAttribute().IsValid(email))
            return new(AuthStatus.InvalidRequest, "ایمیل نامعتبر است.");

        var user = new IdentityUser { UserName = email, Email = email };
        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return new(AuthStatus.InvalidRequest,
                string.Join(" ", result.Errors.Select(error => error.Description)));

        // Public registration may only create Agent accounts.
        var assigned = await userManager.AddToRoleAsync(user, "Agent");
        if (!assigned.Succeeded)
        {
            var deleted = await userManager.DeleteAsync(user);
            if (!deleted.Succeeded)
                logger.LogError("Could not roll back incomplete account creation.");

            return new(AuthStatus.AccountCreationFailed,
                "ساخت حساب کامل نشد. با مدیر سیستم تماس بگیرید.");
        }

        // Do not issue a cookie until the user logs in.
        return new(AuthStatus.Success, "حساب ساخته شد. اکنون وارد شوید.");
    }

    public async Task<AuthResult> LoginAsync(AuthRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
            return InvalidLogin();

        var result = await signInManager.PasswordSignInAsync(
            user, request.Password, isPersistent: false, lockoutOnFailure: true);

        return result.Succeeded
            ? new(AuthStatus.Success, "ورود موفق بود.")
            : InvalidLogin();
    }

    public async Task<SessionUserResponse?> GetCurrentUserAsync(ClaimsPrincipal principal)
    {
        var user = await userManager.GetUserAsync(principal);
        return user is null
            ? null
            : new SessionUserResponse(user.Id, user.Email, principal.IsInRole("Admin"));
    }

    public Task LogoutAsync() => signInManager.SignOutAsync();

    private static AuthResult InvalidLogin() => new(AuthStatus.InvalidCredentials,
        "ورود ناموفق بود. ایمیل و رمز را بررسی کنید. در صورت قفل موقت حساب، بعداً تلاش کنید یا رمز را بازیابی کنید.");
}
#endregion
