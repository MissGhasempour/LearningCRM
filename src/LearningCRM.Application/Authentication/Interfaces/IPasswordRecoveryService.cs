#region Password Recovery Service Contract
using LearningCRM.Application.Authentication.DTOs;

namespace LearningCRM.Application.Authentication.Interfaces;

public interface IPasswordRecoveryService
{
    Task<AuthResult> ForgotPasswordAsync(ForgotPasswordRequest request,
        CancellationToken cancellationToken = default);
    Task<AuthResult> ResetPasswordAsync(ResetPasswordRequest request);
}
#endregion
