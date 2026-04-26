using Microsoft.Data.Sqlite;

namespace DealerStockApi.Data;

public sealed class SqliteConnectionFactory
{
    private readonly string _connectionString;

    public SqliteConnectionFactory(IConfiguration configuration)
    {
        var configuredPath = configuration["Database:Path"] ?? "data/dealer-stock.db";
        var absolutePath = Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(AppContext.BaseDirectory, configuredPath);

        var directory = Path.GetDirectoryName(absolutePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = absolutePath
        }.ToString();
    }

    public SqliteConnection CreateConnection() => new(_connectionString);
}
