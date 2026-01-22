using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using MediatR;
using Microsoft.AspNetCore.Http;
using Shared.Entity;
using Shared.Logging;

namespace Shared.PipelineBehaviors;

[ExcludeFromCodeCoverage]
[SuppressMessage("SonarAnalyzer.CSharp", "S2139", Justification = "This exception is already logged and rethrown.")]
public class LoggingPipelineBehavior<TRequest, TResponse>(ILogQueue logQueue, IHttpContextAccessor httpContextAccessor)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true
    };

    private readonly ILogQueue _logQueue = logQueue ?? throw new ArgumentNullException(nameof(logQueue));
    private readonly HttpContext? _httpContext = httpContextAccessor.HttpContext;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var requestData = JsonSerializer.Serialize(request, JsonOptions);

        var requestId = _httpContext.Items["CorrelationId"]?.ToString() ?? "";
        string username = _httpContext.Items["Username"]?.ToString() ?? "";
        string? userAction = _httpContext.Items["UserAction"]?.ToString() ?? null;
        string message = _httpContext.Items["Message"]?.ToString() ?? "";

        try
        {
            var response = await next();
            var responseData = JsonSerializer.Serialize(response, JsonOptions);
            var entry = new LogEntry
            {
                message = message,
                request_id = new Guid(requestId),
                is_success = true,
                method = requestName,
                log_level = "Information",
                request_data = requestData,
                response_data = responseData,
                username = username,
                created_at_offset = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTimeOffset.UtcNow, "SE Asia Standard Time"),
                user_action = userAction
            };

            _ = _logQueue.EnqueueAsync(entry, cancellationToken);

            return response;
        }
        catch (Exception ex)
        {

            var entry = new LogEntry
            {
                message = message,
                exception = ex.ToString(),
                request_id = new Guid(requestId),
                is_success = false,
                method = requestName,
                log_level = "Error",
                request_data = requestData,
                response_data = null,
                username = username,
                created_at_offset = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTimeOffset.UtcNow, "SE Asia Standard Time"),
                user_action = userAction
            };

            _ = _logQueue.EnqueueAsync(entry, cancellationToken);

            throw;
        }
    }

}