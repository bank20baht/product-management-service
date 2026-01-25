using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Shared.Entity;
using Shared.IRepository;

namespace Shared.Logging;

[ExcludeFromCodeCoverage]
public class DbLogBackgroundService : BackgroundService
{
    private readonly InMemoryLogQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DbLogBackgroundService> _logger;

    public DbLogBackgroundService(InMemoryLogQueue queue, IServiceScopeFactory scopeFactory, ILogger<DbLogBackgroundService> logger)
    {
        _queue = queue ?? throw new ArgumentNullException(nameof(queue));
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("DbLogBackgroundService started");

        var reader = _queue.Reader;

        var batch = new List<LogEntry>();
        const int maxBatchSize = 100;
        const int flushIntervalMs = 2000;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (await reader.WaitToReadAsync(stoppingToken))
                {
                    while (reader.TryRead(out var entry))
                    {
                        batch.Add(entry);
                        if (batch.Count >= maxBatchSize)
                        {
                            break;
                        }
                    }

                    if (batch.Count == 0)
                    {
                        await Task.Delay(flushIntervalMs, stoppingToken);
                        continue;
                    }

                    await PersistBatchAsync(batch, stoppingToken);
                    batch.Clear();
                }
                else
                {
                    await Task.Delay(500, stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error in DbLogBackgroundService loop");
                await Task.Delay(3000, stoppingToken);
            }
        }

        try
        {
            while (reader.TryRead(out var entry))
            {
                batch.Add(entry);
                if (batch.Count >= maxBatchSize)
                {
                    await PersistBatchAsync(batch, CancellationToken.None);
                    batch.Clear();
                }
            }

            if (batch.Count > 0)
            {
                await PersistBatchAsync(batch, CancellationToken.None);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while draining remaining log entries");
        }

        _logger.LogInformation("DbLogBackgroundService stopped");
    }

    private async Task PersistBatchAsync(List<LogEntry> batch, CancellationToken cancellationToken)
    {
        if (batch == null || batch.Count == 0) return;

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<ILogEntryRepository>();
            await repo.BulkInsertLogEntriesAsync(batch, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist log batch");
        }
    }
}
