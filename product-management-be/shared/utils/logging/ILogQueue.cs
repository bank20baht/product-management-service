using Shared.Entity;

namespace Shared.Logging;

public interface ILogQueue
{
    ValueTask EnqueueAsync(LogEntry entry, CancellationToken cancellationToken = default);
}
