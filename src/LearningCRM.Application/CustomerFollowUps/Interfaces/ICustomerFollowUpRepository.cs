#region Customer Follow Up Repository Contract
using LearningCRM.Application.CustomerFollowUps.DTOs;
using LearningCRM.Domain.Entities;

namespace LearningCRM.Application.CustomerFollowUps.Interfaces;

public interface ICustomerFollowUpRepository
{
    Task<bool> CustomerExistsAsync(int customerId, CancellationToken cancellationToken = default);
    Task<List<CustomerFollowUp>> GetAllAsync(int customerId, FollowUpFilter filter,
        DateTimeOffset now, CancellationToken cancellationToken = default);
    Task<CustomerFollowUp?> GetByIdAsync(int customerId, int followUpId,
        CancellationToken cancellationToken = default);
    Task<CustomerFollowUp?> GetForWriteAsync(int customerId, int followUpId,
        CancellationToken cancellationToken = default);
    Task<(List<FollowUpListItemResponse> Items, int TotalCount)> SearchAsync(
        FollowUpFilter filter, string? search, DateTimeOffset? dueFrom,
        DateTimeOffset? dueBefore, DateTimeOffset now, int skip, int pageSize,
        CancellationToken cancellationToken = default);
    void Add(CustomerFollowUp followUp);
    void Remove(CustomerFollowUp followUp);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
#endregion
