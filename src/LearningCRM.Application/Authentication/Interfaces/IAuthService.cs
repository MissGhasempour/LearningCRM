#region Authentication Service Contract
using System.Security.Claims;
using LearningCRM.Application.Authentication.DTOs;

namespace LearningCRM.Application.Authentication.Interfaces;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(RegisterRequest request);
    Task<AuthResult> LoginAsync(AuthRequest request);
    Task<SessionUserResponse?> GetCurrentUserAsync(ClaimsPrincipal principal);
    Task LogoutAsync();
}
#endregion
