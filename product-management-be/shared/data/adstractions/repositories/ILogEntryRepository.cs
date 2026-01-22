using Shared.Dto;
using Shared.Entity;

namespace Shared.IRepository;

public interface ILogEntryRepository
{
    Task BulkInsertLogEntriesAsync(List<LogEntry> logEntries, CancellationToken cancellationToken);
    Task InsertLogEntriesAsync(LogEntry logEntry, CancellationToken cancellationToken);
    Task<List<LogEntry>> ListLogEntryByRequestId(Guid requestId, CancellationToken cancellationToken);
}