#region Local Development Request Guard
using System.Net;

namespace LearningCRM.Api.Infrastructure;

internal static class LocalDevelopmentRequest
{
    public static bool IsAllowed(IWebHostEnvironment environment, HttpContext context) =>
        environment.IsDevelopment() &&
        context.Connection.RemoteIpAddress is { } address &&
        IPAddress.IsLoopback(address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address);
}
#endregion
