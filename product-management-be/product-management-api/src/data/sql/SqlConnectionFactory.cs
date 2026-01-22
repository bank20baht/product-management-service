
using Microsoft.Data.SqlClient;
using Shared.DatabaseContext;

namespace ProductManangent.DatabaseContext;

public class SqlConnectionFactory : ISqlConnectionFactory
{
    private readonly string _connectionString = Environment.GetEnvironmentVariable("MS_SQL_URL") ?? string.Empty;
    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}