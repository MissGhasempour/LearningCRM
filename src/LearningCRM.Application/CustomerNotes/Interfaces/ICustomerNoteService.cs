#region Customer Note Service Contract
using LearningCRM.Application.CustomerNotes.DTOs;
using LearningCRM.Domain.Entities;

namespace LearningCRM.Application.CustomerNotes.Interfaces;

public interface ICustomerNoteService
{
    Task<CustomerNoteListResult> GetAllAsync(int customerId,
        CancellationToken cancellationToken = default);

    Task<CustomerNote?> GetByIdAsync(int customerId, int noteId,
        CancellationToken cancellationToken = default);

    Task<CustomerNoteWriteResult> CreateAsync(int customerId,
        CreateCustomerNoteRequest request, CancellationToken cancellationToken = default);

    Task<CustomerNoteWriteResult> UpdateAsync(int customerId, int noteId,
        UpdateCustomerNoteRequest request, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int customerId, int noteId,
        CancellationToken cancellationToken = default);
}
#endregion
