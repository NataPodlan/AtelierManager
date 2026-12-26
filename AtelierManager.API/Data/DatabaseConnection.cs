using Microsoft.Data.SqlClient;

namespace AtelierManager.API.Data;

public class DatabaseConnection
{
    private readonly string _connectionString;

    public DatabaseConnection(IConfiguration configuration)
    {
        var builder = new SqlConnectionStringBuilder(
            configuration.GetConnectionString("DefaultConnection"));

        builder.CommandTimeout = 120;

        _connectionString = builder.ConnectionString;
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}