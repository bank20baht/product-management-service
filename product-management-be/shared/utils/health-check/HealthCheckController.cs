using System.Diagnostics.CodeAnalysis;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Routing;

namespace Shared.Controller;

[ExcludeFromCodeCoverage]
public static class HealthCheckController
{
    public static void UseHealthCheckController(this IEndpointRouteBuilder routes)
    {
        routes.MapHealthChecks("/health-check", new HealthCheckOptions
        {
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });
    }
}