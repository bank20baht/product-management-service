using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Shared.Extensions;
using static ProductManangent.Configuration.JwtTokenConfiguration;

namespace ProductManangent.Controller;

public static class ServerSentEventController
{
    public static void UseServerSentEventController(this IEndpointRouteBuilder routes)
    {
        var sseRoutes = routes.MapGroup("/api/sse").WithTags("[SSE] Server Sent Event Endpoint");

        sseRoutes.MapGet("product", static (SseEventBus bus, CancellationToken cancellationToken) =>
        {
            return TypedResults.ServerSentEvents(GetHeartRate(cancellationToken, bus));

            static async IAsyncEnumerable<SseItem<string>> GetHeartRate(
                [EnumeratorCancellation] CancellationToken cancellationToken,
                SseEventBus bus)
            {
                await foreach (var ev in bus.SubscribeAsync(cancellationToken))
                {
                    yield return new SseItem<string>($"change");
                }
            }
        });
    }
}