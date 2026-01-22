using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Serilog.Context;

namespace Shared.Middleware;

[ExcludeFromCodeCoverage]
public class RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext context)
    {
        await LogRequestAsync(context);

        var originalBodyStream = context.Response.Body;

        try
        {
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            await LogResponseAsync(context, responseBody);

            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }

    private async Task LogRequestAsync(HttpContext context)
    {
        var request = context.Request;

        request.EnableBuffering();

        var requestBody = string.Empty;
        if (request.ContentLength > 0)
        {
            using var reader = new StreamReader(
                request.Body,
                encoding: Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                bufferSize: 1024,
                leaveOpen: true);

            requestBody = await reader.ReadToEndAsync();
            request.Body.Position = 0;
        }

        var requestLog = new StringBuilder();
        requestLog.AppendLine("=== INCOMING REQUEST ===");
        requestLog.AppendLine($"Method: {request.Method}");
        requestLog.AppendLine($"Path: {request.Path}");
        requestLog.AppendLine($"QueryString: {request.QueryString}");

        using (LogContext.PushProperty("request_data", requestBody.ToString()))
        {
#pragma warning disable CA2254
            _logger.LogInformation(requestLog.ToString());
#pragma warning restore CA2254
        }


    }

    private async Task LogResponseAsync(HttpContext context, MemoryStream responseBody)
    {
        var response = context.Response;

        responseBody.Seek(0, SeekOrigin.Begin);
        var responseBodyText = await new StreamReader(responseBody).ReadToEndAsync();

        var responseLog = new StringBuilder();
        responseLog.AppendLine("=== OUTGOING RESPONSE ===");
        responseLog.AppendLine($"StatusCode: {response.StatusCode}");

        using (LogContext.PushProperty("response_data", responseBodyText.ToString()))
        {
#pragma warning disable CA2254
            _logger.LogInformation(responseLog.ToString());
#pragma warning restore CA2254
        }

    }
}