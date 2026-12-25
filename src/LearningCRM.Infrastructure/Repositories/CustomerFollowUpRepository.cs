#region Customer Follow Up Repository Implementation
using LearningCRM.Application.CustomerFollowUps.DTOs;
using LearningCRM.Application.CustomerFollowUps.Interfaces;
using LearningCRM.Domain.Entities;
using LearningCRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LearningCRM.Infrastructure.Repositories;

public sealed class CustomerFollowUpRepository(AppDbContext db) : ICustomerFollowUpRepository
{
    public Task<bool> CustomerExistsAsync(int customerId, CancellationToken cancellationToken = default)
        => db.Customers.AnyAsync(customer => customer.Id == customerId, cancellationToken);

    public Task<List<CustomerFollowUp>> GetAllAsync(int customerId, FollowUpFilter filter,
        DateTimeOffset now, CancellationToken cancellationToken = default)
        => ApplyFilter(db.CustomerFollowUps.AsNoTracking()
                .Where(followUp => followUp.CustomerId == customerId), filter, now)
            .OrderBy(followUp => followUp.IsCompleted)
            .ThenBy(followUp => followUp.DueAt)
            .ThenBy(followUp => followUp.Id)
            .ToListAsync(cancellationToken);

    public Task<CustomerFollowUp?> GetByIdAsync(int customerId, int followUpId,
        CancellationToken cancellationToken = default)
        => db.CustomerFollowUps.AsNoTracking().FirstOrDefaultAsync(
            followUp => followUp.CustomerId == customerId && followUp.Id == followUpId,
            cancellationToken);

    public Task<CustomerFollowUp?> GetForWriteAsync(int customerId, int followUpId,
        CancellationToken cancellationToken = default)
        => db.CustomerFollowUps.AsTracking().FirstOrDefaultAsync(
            followUp => followUp.CustomerId == customerId && followUp.Id == followUpId,
            cancellationToken);

    public async Task<(List<FollowUpListItemResponse> Items, int TotalCount)> SearchAsync(
        FollowUpFilter filter, string? search, DateTimeOffset? dueFrom,
        DateTimeOffset? dueBefore, DateTimeOffset now, int skip, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query =
            from followUp in ApplyFilter(db.CustomerFollowUps.AsNoTracking(), filter, now)
            join customer in db.Customers.AsNoTracking()
                on followUp.CustomerId equals customer.Id
            select new FollowUpListItemResponse
            {
                Id = followUp.Id,
                CustomerId = customer.Id,
                CustomerName = customer.FullName,
                Title = followUp.Title,
                Description = followUp.Description,
                DueAt = followUp.DueAt,
                IsCompleted = followUp.IsCompleted,
                CreatedAt = followUp.CreatedAt
            };

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(item => item.CustomerName.Contains(search) || item.Title.Contains(search));
        if (dueFrom is DateTimeOffset from)
            query = query.Where(item => item.DueAt >= from);
        if (dueBefore is DateTimeOffset before)
            query = query.Where(item => item.DueAt < before);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(item => item.IsCompleted)
            .ThenBy(item => item.DueAt)
            .ThenBy(item => item.Id)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    private static IQueryable<CustomerFollowUp> ApplyFilter(
        IQueryable<CustomerFollowUp> query, FollowUpFilter filter, DateTimeOffset now)
        => filter switch
        {
            FollowUpFilter.All => query,
            FollowUpFilter.Pending => query.Where(item => !item.IsCompleted),
            FollowUpFilter.Completed => query.Where(item => item.IsCompleted),
            FollowUpFilter.Overdue => query.Where(item => !item.IsCompleted && item.DueAt < now),
            _ => throw new ArgumentOutOfRangeException(nameof(filter))
        };

    public void Add(CustomerFollowUp followUp) => db.CustomerFollowUps.Add(followUp);
    public void Remove(CustomerFollowUp followUp) => db.CustomerFollowUps.Remove(followUp);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await db.SaveChangesAsync(cancellationToken);
    }
}
#endregion
