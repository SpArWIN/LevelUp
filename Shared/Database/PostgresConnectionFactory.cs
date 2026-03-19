using System.Data;
using Npgsql;

namespace Shared.Database;

public sealed class PostgresConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public PostgresConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IDbConnection CreateConnection() =>
        new NpgsqlConnection(_connectionString);
}
