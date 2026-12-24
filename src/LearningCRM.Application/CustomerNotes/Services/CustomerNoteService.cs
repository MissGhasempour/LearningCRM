#region Customer Note Application Service
using LearningCRM.Application.CustomerNotes.DTOs;
using LearningCRM.Application.CustomerNotes.Interfaces;
using LearningCRM.Domain.Entities;

namespace LearningCRM.Application.CustomerNotes.Services;

public sealed class CustomerNoteService(ICustomerNoteRepository repository)
    : ICustomerNoteService
{
    public async Task<CustomerNoteListResult> GetAllAsync(int customerId,
        CancellationToken cancellationToken = default)
    {
        if (!await repository.CustomerExistsAsync(customerId, cancellationToken))
            return new(false, Array.Empty<CustomerNote>());

        var notes = await repository.GetAllAsync(customerId, cancellationToken);
        return new(true, notes);
    }

    public Task<CustomerNote?> GetByIdAsync(int customerId, int noteId,
        CancellationToken cancellationToken = default)
        => repository.GetByIdAsync(customerId, noteId, cancellationToken);

    public async Task<CustomerNoteWriteResult> CreateAsync(int customerId,
        CreateCustomerNoteRequest request, CancellationToken cancellationToken = default)
    {
        if (!await repository.CustomerExistsAsync(customerId, cancellationToken))
            return new(CustomerNoteWriteStatus.CustomerNotFound);

        if (string.IsNullOrWhiteSpace(request.Text) || request.Text.Length > 2000)
            return new(CustomerNoteWriteStatus.InvalidText);

        var note = new CustomerNote
        {
            CustomerId = customerId,
            Text = request.Text.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };

        repository.Add(note);
        await repository.SaveChangesAsync(cancellationToken);
        return new(CustomerNoteWriteStatus.Success, note);
    }

    public async Task<CustomerNoteWriteResult> UpdateAsync(int customerId, int noteId,
        UpdateCustomerNoteRequest request, CancellationToken cancellationToken = default)
    {
        var note = await repository.GetForWriteAsync(customerId, noteId, cancellationToken);

        if (note is null)
            return new(CustomerNoteWriteStatus.NoteNotFound);

        if (string.IsNullOrWhiteSpace(request.Text) || request.Text.Length > 2000)
            return new(CustomerNoteWriteStatus.InvalidText);

        note.Text = request.Text.Trim();
        await repository.SaveChangesAsync(cancellationToken);
        return new(CustomerNoteWriteStatus.Success, note);
    }

    public async Task<bool> DeleteAsync(int customerId, int noteId,
        CancellationToken cancellationToken = default)
    {
        var note = await repository.GetForWriteAsync(customerId, noteId, cancellationToken);

        if (note is null)
            return false;

        repository.Remove(note);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
#endregion
