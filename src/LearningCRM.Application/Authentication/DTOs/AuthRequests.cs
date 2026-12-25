#region Authentication Request DTOs
using System.ComponentModel.DataAnnotations;

namespace LearningCRM.Application.Authentication.DTOs;

public class AuthRequest
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(256)]
    public string Password { get; set; } = string.Empty;
}

public sealed class RegisterRequest
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(256, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}

public class ForgotPasswordRequest
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;
}

public sealed class ResetPasswordRequest : ForgotPasswordRequest
{
    [Required, StringLength(4096)]
    public string Token { get; set; } = string.Empty;

    [Required, StringLength(256, MinimumLength = 8)]
    public string NewPassword { get; set; } = string.Empty;
}
#endregion
