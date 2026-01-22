using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Http;
using Serilog.Context;
namespace Shared.Middleware;

[ExcludeFromCodeCoverage]
public class RequestHeaderMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = Guid.NewGuid().ToString();
        var bangkokTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

        var user = context.User;
        var username = user.FindFirst("oa_username")?.Value ?? string.Empty;

        context.Items["CorrelationId"] = correlationId;
        context.Items["Username"] = username;

        using (LogContext.PushProperty("request_id", correlationId))
        using (LogContext.PushProperty("username", username))
        using (LogContext.PushProperty("created_at_offset", TimeZoneInfo.ConvertTime(new DateTimeOffset(DateTime.UtcNow, TimeSpan.Zero), bangkokTimeZone)))
        {
            await _next(context);
        }

    }
}
