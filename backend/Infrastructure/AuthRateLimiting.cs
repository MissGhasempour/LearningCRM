#region Authentication Rate Limiting
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace LearningCRM.Api.Infrastructure;

public static class AuthRateLimiting
{
    public static IServiceCollection AddAuthRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("Login", context => ByIp(context, 10));
            options.AddPolicy("Registration", context => ByIp(context, 5));
            options.AddPolicy("PasswordRecovery", context => ByIp(context, 5));
        });

        return services;
    }

    private static RateLimitPartition<string> ByIp(HttpContext context, int permitLimit)
    {
        var address = context.Connection.RemoteIpAddress;
        if (address?.IsIPv4MappedToIPv6 == true)
            address = address.MapToIPv4();

        return RateLimitPartition.GetFixedWindowLimiter(
            address?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            });
    }
}
#endregion
