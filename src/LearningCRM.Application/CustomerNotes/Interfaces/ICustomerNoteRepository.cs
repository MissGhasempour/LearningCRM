#region Customer Note Repository Contract
using LearningCRM.Domain.Entities;

namespace LearningCRM.Application.CustomerNotes.Interfaces;

public interface ICustomerNoteRepository
{
    Task<bool> CustomerExistsAsync(int customerId, CancellationToken cancellationToken = default);

    Task<List<CustomerNote>> GetAllAsync(int customerId, CancellationToken cancellationToken = default);

    Task<CustomerNote?> GetByIdAsync(int customerId, int noteId,
        CancellationToken cancellationToken = default);

    Task<CustomerNote?> GetForWriteAsync(int customerId, int noteId,
        CancellationToken cancellationToken = default);

    void Add(CustomerNote note);
    void Remove(CustomerNote note);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
#endregion
