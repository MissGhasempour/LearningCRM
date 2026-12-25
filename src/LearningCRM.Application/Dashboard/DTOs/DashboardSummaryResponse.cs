#region Dashboard Summary DTO

namespace LearningCRM.Application.Dashboard.DTOs;

public sealed record DashboardSummaryResponse(
    int TotalCustomers,
    int ActiveCustomers,
    int PendingFollowUps,
    int CompletedFollowUps,
    int OverdueFollowUps,
    int TodayFollowUps
);

#endregion
