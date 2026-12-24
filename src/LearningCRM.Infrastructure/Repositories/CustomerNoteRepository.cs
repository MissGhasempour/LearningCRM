#region Customer Note Repository Implementation
using LearningCRM.Application.CustomerNotes.Interfaces;
using LearningCRM.Domain.Entities;
using LearningCRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LearningCRM.Infrastructure.Repositories;

public sealed class CustomerNoteRepository(AppDbContext db) : ICustomerNoteRepository
{
    public Task<bool> CustomerExistsAsync(int customerId,
        CancellationToken cancellationToken = default)
        => db.Customers.AnyAsync(customer => customer.Id == customerId, cancellationToken);

    public Task<List<CustomerNote>> GetAllAsync(int customerId,
        CancellationToken cancellationToken = default)
        => db.CustomerNotes.AsNoTracking()
            .Where(note => note.CustomerId == customerId)
            .OrderByDescending(note => note.CreatedAt)
            .ThenByDescending(note => note.Id)
            .ToListAsync(cancellationToken);

    public Task<CustomerNote?> GetByIdAsync(int customerId, int noteId,
        CancellationToken cancellationToken = default)
        => db.CustomerNotes.AsNoTracking().FirstOrDefaultAsync(
            note => note.CustomerId == customerId && note.Id == noteId,
            cancellationToken);

    public Task<CustomerNote?> GetForWriteAsync(int customerId, int noteId,
        CancellationToken cancellationToken = default)
        => db.CustomerNotes.AsTracking().FirstOrDefaultAsync(
            note => note.CustomerId == customerId && note.Id == noteId,
            cancellationToken);

    public void Add(CustomerNote note) => db.CustomerNotes.Add(note);

    public void Remove(CustomerNote note) => db.CustomerNotes.Remove(note);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await db.SaveChangesAsync(cancellationToken);
    }
}
#endregion
