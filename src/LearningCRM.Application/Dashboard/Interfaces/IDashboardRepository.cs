#region Dashboard Repository Contract

using LearningCRM.Application.Dashboard.DTOs;

namespace LearningCRM.Application.Dashboard.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardSummaryResponse> GetSummaryAsync(
        DateTimeOffset now,
        DateTimeOffset todayStartUtc,
        DateTimeOffset tomorrowStartUtc,
        CancellationToken cancellationToken = default);
}

#endregion
