using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;
using ProductManangent.Configuration;
using ProductManangent.Controller;
using Shared.Configuration;

namespace ProductManangent;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Logging.ClearProviders();

        builder.Logging.ClearProviders();
        DotNetEnv.Env.Load();

        var configuration = new Configuration.Configuration();
        SwaggerConfiguration.ConfigurationServices(builder.Services);
        SharedDependencyInjection.ConfigureServices(builder.Services);
        DependencyInjectionConfiguration.ConfigureServices(builder.Services, configuration);

        JwtTokenConfiguration.ConfigureServices(builder.Services);
        SerilogConfiguration.ConfigureHost(builder.Host);

        var app = builder.Build();
        SharedWebApplication.ConfigureApp(app);

        if (app.Environment.IsDevelopment())
        {
            app.UseOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseProductController();
        app.UseServerSentEventController();

        app.MapGet("events", static (CancellationToken ct) =>
        {
            return TypedResults.ServerSentEvents(GetHeartRate(ct));

            static async IAsyncEnumerable<SseItem<int>> GetHeartRate([EnumeratorCancellation] CancellationToken cancellationToken)
            {
                while (cancellationToken.IsCancellationRequested is false)
                {
                    var heartRate = Random.Shared.Next(60, 100);
                    yield return new SseItem<int>(heartRate, eventType: "heartRate");

                    await Task.Delay(2000, cancellationToken);
                }
            }

        });

        await app.RunAsync();
    }
}