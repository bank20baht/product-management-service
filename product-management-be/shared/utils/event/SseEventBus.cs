using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
public record SseEvent(string Type, object Data);
[ExcludeFromCodeCoverage]
public class SseEventBus
{
    private readonly ConcurrentDictionary<Guid, Channel<string>> _clients = new();

    public IAsyncEnumerable<string> SubscribeAsync(CancellationToken ct)
    {
        var id = Guid.NewGuid();
        var channel = Channel.CreateUnbounded<string>();

        _clients.TryAdd(id, channel);

        return Read(channel, id, ct);
    }

    private async IAsyncEnumerable<string> Read(
        Channel<string> channel,
        Guid id,
        [EnumeratorCancellation] CancellationToken ct)
    {
        try
        {
            await foreach (var msg in channel.Reader.ReadAllAsync(ct))
                yield return msg;
        }
        finally
        {
            _clients.TryRemove(id, out _);
        }
    }

    public async Task PublishAsync(string message)
    {
        foreach (var client in _clients.Values)
        {
            await client.Writer.WriteAsync(message);
        }
    }
}