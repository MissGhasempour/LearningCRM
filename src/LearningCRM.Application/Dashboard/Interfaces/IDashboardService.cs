#region Dashboard Service Contract

using LearningCRM.Application.Dashboard.DTOs;

namespace LearningCRM.Application.Dashboard.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryResponse> GetSummaryAsync(
        CancellationToken cancellationToken = default);
}

#endregion
