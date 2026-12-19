#region Customer Repository Contract
using LearningCRM.Domain.Entities;

namespace LearningCRM.Application.Customers.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    // The returned entity can be modified and persisted in the same request.
    Task<Customer?> GetForWriteAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> PhoneExistsAsync(
        string phoneNumber, int? excludedCustomerId = null,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Customer> Items, int TotalCount)> SearchAsync(
        string? search, int skip, int pageSize, CancellationToken cancellationToken = default);

    void Add(Customer customer);
    void Remove(Customer customer);

    // False means a unique-constraint violation, not an arbitrary database error.
    Task<bool> TrySaveChangesAsync(CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
#endregion
