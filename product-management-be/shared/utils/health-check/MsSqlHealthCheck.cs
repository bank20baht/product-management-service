using System.Diagnostics.CodeAnalysis;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Shared.Utils;

[ExcludeFromCodeCoverage]
public class MsSqlHealthCheck : IHealthCheck
{
    private readonly string connectionString = Environment.GetEnvironmentVariable("MS_SQL_URL") ?? string.Empty;
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var connectionStr = connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries);
        var dataSource = connectionStr[0];
        try
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            var serverVersion = connection.ServerVersion;
            var result = await connection.QueryFirstOrDefaultAsync<int>("SELECT 1");
            if (result == 1)
            {
                return HealthCheckResult.Healthy($"Successfully connected to the database. {dataSource} (SQL Server {serverVersion})");
            }
            else
            {

                return HealthCheckResult.Unhealthy($"Failed to connect to the database. {dataSource} (SQL Server {serverVersion}) Please check the connection settings or database server status. {dataSource}");
            }
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy($"Database {dataSource} connection failed: {ex.Message}");
        }

    }
}