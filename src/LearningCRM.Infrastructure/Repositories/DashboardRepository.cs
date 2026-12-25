#region Dashboard Repository Implementation

using LearningCRM.Application.Dashboard.DTOs;
using LearningCRM.Application.Dashboard.Interfaces;
using LearningCRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LearningCRM.Infrastructure.Repositories;

public sealed class DashboardRepository(
    AppDbContext db
) : IDashboardRepository
{
    public async Task<DashboardSummaryResponse> GetSummaryAsync(
        DateTimeOffset now,
        DateTimeOffset todayStartUtc,
        DateTimeOffset tomorrowStartUtc,
        CancellationToken cancellationToken = default)
    {
        var totalCustomers = await db.Customers
            .CountAsync(cancellationToken);

        var activeCustomers = await db.Customers
            .CountAsync(customer => customer.IsActive, cancellationToken);

        var pendingFollowUps = await db.CustomerFollowUps
            .CountAsync(item => !item.IsCompleted, cancellationToken);

        var completedFollowUps = await db.CustomerFollowUps
            .CountAsync(item => item.IsCompleted, cancellationToken);

        var overdueFollowUps = await db.CustomerFollowUps
            .CountAsync(item => !item.IsCompleted &&
                                item.DueAt < now, cancellationToken);

        var todayFollowUps = await db.CustomerFollowUps
            .CountAsync(item => !item.IsCompleted &&
                                item.DueAt >= todayStartUtc &&
                                item.DueAt < tomorrowStartUtc, cancellationToken);

        return new DashboardSummaryResponse(
            totalCustomers,
            activeCustomers,
            pendingFollowUps,
            completedFollowUps,
            overdueFollowUps,
            todayFollowUps);
    }
}

#endregion
