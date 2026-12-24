#region Customer Repository Implementation
using LearningCRM.Infrastructure.Persistence;
using LearningCRM.Application.Customers.Interfaces;
using LearningCRM.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;



namespace LearningCRM.Infrastructure.Repositories;

// Transitional location: move together with AppDbContext in the Infrastructure phase.
public sealed class CustomerRepository(AppDbContext db) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => db.Customers.AsNoTracking().FirstOrDefaultAsync(
            customer => customer.Id == id, cancellationToken);

    public Task<Customer?> GetForWriteAsync(int id, CancellationToken cancellationToken = default)
        => db.Customers.AsTracking().FirstOrDefaultAsync(
            customer => customer.Id == id, cancellationToken);

    public async Task<bool> PhoneExistsAsync(
        string phoneNumber, int? excludedCustomerId = null,
        CancellationToken cancellationToken = default)
    {
        var query = db.Customers.AsNoTracking().Where(
            customer => customer.PhoneNumber == phoneNumber);

        if (excludedCustomerId is int id)
            query = query.Where(customer => customer.Id != id);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<Customer> Items, int TotalCount)> SearchAsync(
        string? search, int skip, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = db.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(customer =>
                customer.FullName.Contains(search) ||
                customer.PhoneNumber.Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var customers = await query
            .OrderBy(customer => customer.Id)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (customers, totalCount);
    }

    public void Add(Customer customer) => db.Customers.Add(customer);

    public void Remove(Customer customer) => db.Customers.Remove(customer);

    public async Task<bool> TrySaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is SqlException sqlException &&
            (sqlException.Number == 2601 || sqlException.Number == 2627))
        {
            // Preserve the original duplicate-key handling for concurrent writes.
            return false;
        }
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await db.SaveChangesAsync(cancellationToken);
    }
}
#endregion
