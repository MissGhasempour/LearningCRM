#region Customer Follow Up Service Contract
using LearningCRM.Application.CustomerFollowUps.DTOs;
using LearningCRM.Domain.Entities;

namespace LearningCRM.Application.CustomerFollowUps.Interfaces;

public interface ICustomerFollowUpService
{
    Task<FollowUpResult<List<CustomerFollowUp>>> GetAllAsync(int customerId, string? status,
        CancellationToken cancellationToken = default);
    Task<CustomerFollowUp?> GetByIdAsync(int customerId, int followUpId,
        CancellationToken cancellationToken = default);
    Task<FollowUpResult<CustomerFollowUp>> CreateAsync(int customerId,
        CreateCustomerFollowUpRequest request, CancellationToken cancellationToken = default);
    Task<FollowUpResult<CustomerFollowUp>> UpdateAsync(int customerId, int followUpId,
        UpdateCustomerFollowUpRequest request, CancellationToken cancellationToken = default);
    Task<FollowUpResult<CustomerFollowUp>> UpdateStatusAsync(int customerId, int followUpId,
        UpdateFollowUpStatusRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int customerId, int followUpId, CancellationToken cancellationToken = default);
    Task<FollowUpResult<FollowUpPageResponse>> SearchAsync(string? status, string? search,
        int page, int pageSize, DateTimeOffset? dueFrom, DateTimeOffset? dueBefore,
        CancellationToken cancellationToken = default);
}
#endregion
