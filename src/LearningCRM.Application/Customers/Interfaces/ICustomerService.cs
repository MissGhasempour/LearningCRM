#region Customer Service Contract
using LearningCRM.Application.Customers.DTOs;
using LearningCRM.Domain.Entities;

namespace LearningCRM.Application.Customers.Interfaces;

public interface ICustomerService
{
    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CustomerWriteResult> CreateAsync(
        CreateCustomerRequest request, CancellationToken cancellationToken = default);
    Task<CustomerWriteResult> UpdateAsync(
        int id, UpdateCustomerRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<CustomerPageResult> GetAllAsync(
        string? search, int page, int pageSize, CancellationToken cancellationToken = default);
}
#endregion
