
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Dapper;
using FastMember;
using Microsoft.Data.SqlClient;
using Shared.DatabaseContext;
using Shared.Dto;
using Shared.Entity;
using Shared.IRepository;

namespace Shared.Repository;

[ExcludeFromCodeCoverage]
public class LogEntryRepository(ISqlConnectionFactory connectionFactory) : ILogEntryRepository
{
    private readonly ISqlConnectionFactory _connectionFactory = connectionFactory;

    public async Task BulkInsertLogEntriesAsync(List<LogEntry> logEntries, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using var bulkCopy = new SqlBulkCopy(connection);

        bulkCopy.DestinationTableName = "LogEntries";
        bulkCopy.BatchSize = 200;

        bulkCopy.ColumnMappings.Add("message", "message");
        bulkCopy.ColumnMappings.Add("exception", "exception");
        bulkCopy.ColumnMappings.Add("request_id", "request_id");
        bulkCopy.ColumnMappings.Add("is_success", "is_success");
        bulkCopy.ColumnMappings.Add("method", "method");
        bulkCopy.ColumnMappings.Add("log_level", "log_level");
        bulkCopy.ColumnMappings.Add("request_data", "request_data");
        bulkCopy.ColumnMappings.Add("response_data", "response_data");
        bulkCopy.ColumnMappings.Add("created_at_offset", "created_at_offset");
        bulkCopy.ColumnMappings.Add("username", "username");
        bulkCopy.ColumnMappings.Add("user_action", "user_action");

        var dataTable = new DataTable();
        using (var reader = ObjectReader.Create(logEntries))
        {
            dataTable.Load(reader);
        }

        await bulkCopy.WriteToServerAsync(dataTable, cancellationToken);

    }

    public async Task InsertLogEntriesAsync(LogEntry logEntry, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO LogEntries 
            (message, exception, request_id, is_success, method, log_level, request_data, response_data, created_at_offset, username, user_action)
            VALUES 
            (@message, @exception, @request_id, @is_success, @method, @log_level, @request_data, @response_data, @created_at_offset, @username, @user_action)";
        command.Parameters.AddWithValue("@message", logEntry.message ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@exception", logEntry.exception ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@request_id", logEntry.request_id);
        command.Parameters.AddWithValue("@is_success", logEntry.is_success);
        command.Parameters.AddWithValue("@method", logEntry.method ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@log_level", logEntry.log_level ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@request_data", logEntry.request_data ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@response_data", logEntry.response_data ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@created_at_offset", logEntry.created_at_offset);
        command.Parameters.AddWithValue("@username", logEntry.username ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@user_action", logEntry.user_action ?? (object)DBNull.Value);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<List<LogEntry>> ListLogEntryByRequestId(Guid requestId, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        var logEntry = (await connection.QueryAsync<LogEntry>("SELECT * FROM LogEntries WHERE request_id = @requestId",
        new { requestId })).ToList();
        return logEntry;
    }

}