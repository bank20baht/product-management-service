using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Builder;
using Serilog;
using Serilog.Events;

namespace Shared.Configuration;

[ExcludeFromCodeCoverage]
public static class SerilogConfiguration
{
    public static void ConfigureHost(ConfigureHostBuilder host)
    {

        Log.Logger = new LoggerConfiguration()
           .Enrich.FromLogContext()
           .MinimumLevel.Override("Microsoft.AspNetCore.Hosting.Diagnostics", LogEventLevel.Warning)
           .MinimumLevel.Override("Microsoft.AspNetCore.Routing.EndpointMiddleware", LogEventLevel.Warning)
           .WriteTo.Console(outputTemplate: "[{Timestamp:yyyy-MM-ddTHH:mm:ss.fffzzz} {Level:u3} {request_id}] {channel} {Message:lj}{NewLine}{Exception}")
           .CreateLogger();

        host.UseSerilog();
    }
}