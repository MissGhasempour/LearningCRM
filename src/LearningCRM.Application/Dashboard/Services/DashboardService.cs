#region Dashboard Application Service

using LearningCRM.Application.Dashboard.DTOs;
using LearningCRM.Application.Dashboard.Interfaces;

namespace LearningCRM.Application.Dashboard.Services;

public sealed class DashboardService(
    IDashboardRepository repository,
    TimeProvider timeProvider
) : IDashboardService
{
    public async Task<DashboardSummaryResponse> GetSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        var now = timeProvider.GetUtcNow();

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
            "Iran Standard Time");

        var localNow = TimeZoneInfo.ConvertTime(now, timeZone);

        var localToday = DateTime.SpecifyKind(
            localNow.Date,
            DateTimeKind.Unspecified);

        var todayStartUtc = new DateTimeOffset(
            TimeZoneInfo.ConvertTimeToUtc(localToday, timeZone));

        var tomorrowStartUtc = new DateTimeOffset(
            TimeZoneInfo.ConvertTimeToUtc(localToday.AddDays(1), timeZone));

        return await repository.GetSummaryAsync(
            now,
            todayStartUtc,
            tomorrowStartUtc,
            cancellationToken);
    }
}

#endregion
