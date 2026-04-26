using Dapper;

namespace DealerStockApi.Data;

public sealed class DbInitializer
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public DbInitializer(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task InitializeAsync()
    {
        const string sql = """
            CREATE TABLE IF NOT EXISTS Dealers (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Cars (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                DealerId INTEGER NOT NULL,
                Make TEXT NOT NULL,
                Model TEXT NOT NULL,
                Year INTEGER NOT NULL,
                StockLevel INTEGER NOT NULL,
                CreatedAt TEXT NOT NULL,
                FOREIGN KEY (DealerId) REFERENCES Dealers(Id) ON DELETE CASCADE,
                UNIQUE (DealerId, Make, Model, Year)
            );

            CREATE INDEX IF NOT EXISTS IX_Cars_DealerId ON Cars(DealerId);
            CREATE INDEX IF NOT EXISTS IX_Cars_Make_Model ON Cars(Make, Model);
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await connection.ExecuteAsync(sql);
    }
}
