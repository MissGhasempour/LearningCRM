#region Authentication Results
namespace LearningCRM.Application.Authentication.DTOs;

public enum AuthStatus
{
    Success,
    InvalidRequest,
    InvalidCredentials,
    AccountCreationFailed
}

public sealed record AuthResult(AuthStatus Status, string Message);

public sealed record SessionUserResponse(string Id, string? Email, bool IsAdmin);
#endregion
