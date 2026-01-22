using Microsoft.Data.SqlClient;

namespace Shared.DatabaseContext;

public interface ISqlConnectionFactory
{
    SqlConnection CreateConnection();
}