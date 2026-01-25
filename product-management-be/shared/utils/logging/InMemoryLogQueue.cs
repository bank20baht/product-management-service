using System.Diagnostics.CodeAnalysis;
using System.Threading.Channels;
using Shared.Entity;

namespace Shared.Logging;

[ExcludeFromCodeCoverage]
public class InMemoryLogQueue : ILogQueue
{
    private readonly Channel<LogEntry> _channel;

    public InMemoryLogQueue(int capacity = 10000)
    {
        var options = new BoundedChannelOptions(capacity)
        {
            SingleReader = true,
            SingleWriter = false,
            FullMode = BoundedChannelFullMode.DropOldest
        };

        _channel = Channel.CreateBounded<LogEntry>(options);
    }

    public ValueTask EnqueueAsync(LogEntry entry, CancellationToken cancellationToken = default)
    {
        // Best-effort, non-blocking enqueue. If channel is full, oldest will be dropped.
        return _channel.Writer.WriteAsync(entry, cancellationToken);
    }

    internal ChannelReader<LogEntry> Reader => _channel.Reader;
    internal ChannelWriter<LogEntry> Writer => _channel.Writer;
}
