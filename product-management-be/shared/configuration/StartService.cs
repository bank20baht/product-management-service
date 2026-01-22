
using System.Net;
using System.Net.Sockets;
using Shared.DatabaseContext;
using Shared.Entity;
using Shared.IRepository;
namespace Shared.Configuration;

public class StartupDiagnostics(ILogEntryRepository logEntryRepository, ISqlConnectionFactory connectionFactory)
{
    private readonly ILogEntryRepository _logEntryRepository = logEntryRepository;
    private readonly ISqlConnectionFactory _connectionFactory = connectionFactory;
    public async Task Configure()
    {
        var hostName = Dns.GetHostName();
        var ipAddresses = Dns.GetHostAddresses(hostName)
                             .Where(ip => ip.AddressFamily == AddressFamily.InterNetwork)
                             .Select(ip => ip.ToString());
        var ip = string.Join(", ", ipAddresses);

        var request_id = Guid.NewGuid();

        // var host = Environment.MachineName;
        List<LogEntry> logEntries = new List<LogEntry>();

        var entryStart = new LogEntry
        {
            message = $"Starting Customer Service API at {Environment.MachineName} / {ip}",
            request_id = request_id,
            is_success = true,
            method = "Startup Diagnostics",
            log_level = "Information",
            request_data = null,
            response_data = null,
            username = "SEVER",
            created_at_offset = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTimeOffset.UtcNow, "SE Asia Standard Time")
        };
        Console.WriteLine(entryStart.message);

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var dataSource = connection.DataSource;
        var serverVersion = connection.ServerVersion;

        var entryDatabase = new LogEntry
        {
            message = $"Database connected at {dataSource} (SQL Server {serverVersion})",
            request_id = request_id,
            is_success = true,
            method = "Startup Diagnostics",
            log_level = "Information",
            request_data = null,
            response_data = null,
            username = "SEVER",
            created_at_offset = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTimeOffset.UtcNow, "SE Asia Standard Time")
        };
        Console.WriteLine(entryDatabase.message);

        logEntries.Add(entryStart);
        logEntries.Add(entryDatabase);

        await _logEntryRepository.BulkInsertLogEntriesAsync(logEntries, CancellationToken.None);

    }


    public async Task<bool> CheckApiReachableAsync(string baseUrl, CancellationToken ct = default)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };

        try
        {
            var response = await client.GetAsync(baseUrl, ct);
            return response.StatusCode != 0;
        }
        catch
        {
            return false;
        }
    }

}