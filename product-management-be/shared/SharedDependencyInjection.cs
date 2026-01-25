using System.Diagnostics.CodeAnalysis;
using System.IO.Compression;
using System.Reflection;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.DependencyInjection;
using Shared.Configuration;
using Shared.DatabaseContext;
using Shared.IRepository;
using Shared.Logging;
using Shared.PipelineBehaviors;
using Shared.Repository;
using Shared.Service;
using Shared.Utils;
using Prometheus;

namespace Shared.Configuration;

[ExcludeFromCodeCoverage]
public static class SharedDependencyInjection
{
    public static void ConfigureServices(IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.UseHttpClientMetrics();
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.Providers.Add<BrotliCompressionProvider>();
            options.Providers.Add<GzipCompressionProvider>();
        });

        services.Configure<BrotliCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.Fastest;
        });

        services.Configure<GzipCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.SmallestSize;
        });

        services.AddHttpClient("HEALTH_APIGEE_CLIENT", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(3);
            client.DefaultRequestHeaders.ConnectionClose = true;
        });

        services.AddMediatR(Assembly.GetExecutingAssembly());
        services.AddSingleton<SseEventBus>();

        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingPipelineBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehavior<,>));
        services.AddScoped<ILogEntryRepository, LogEntryRepository>();
        services.AddScoped<StartupDiagnostics>();

        services.AddTransient<AccessTokenService>();
        services.AddTransient<RefreshTokenService>();

        services.AddMemoryCache();
        services.AddSingleton<IStore, Store>();


        services.AddScoped<ILogEntryRepository, LogEntryRepository>();

        // Queue-based DB logging
        services.AddSingleton<InMemoryLogQueue>();
        services.AddSingleton<ILogQueue>(sp => sp.GetRequiredService<InMemoryLogQueue>());
        services.AddHostedService<DbLogBackgroundService>();

        services.AddHealthChecks()
            .AddCheck<MsSqlHealthCheck>("MsSqlHealthCheck");

    }
}
