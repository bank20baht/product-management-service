using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Prometheus;
using Shared.Configuration;
using Shared.Controller;
using Shared.Middleware;
[ExcludeFromCodeCoverage]
public static class SharedWebApplication
{
    public static void ConfigureApp(WebApplication application)
    {
        application.UseCors("AllowOrigin");
        application.UseAuthentication();
        application.UseAuthorization();
        application.UseResponseCompression();
        application.UseMiddleware<RequestHeaderMiddleware>();
        // application.UseMiddleware<RequestResponseLoggingMiddleware>();
        application.UseMiddleware<ExceptionHandlingMiddleware>();

        application.Lifetime.ApplicationStarted.Register(() =>
        {
            _ = Task.Run(async () =>
            {
                using var scope = application.Services.CreateScope();
                var bootstrap = scope.ServiceProvider.GetRequiredService<StartupDiagnostics>();
                await bootstrap.Configure();
            });
        });
        application.UseMetricServer();
        application.UseHttpMetrics();

        application.UseHealthCheckController();
    }
}