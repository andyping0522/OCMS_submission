using Dapper;
using DealerStockApi.Data;
using DealerStockApi.Security;
using FastEndpoints;
using Microsoft.Data.Sqlite;

namespace DealerStockApi.Features.Cars;

public sealed class AddCarEndpoint : Endpoint<AddCarRequest, CarDto>
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public AddCarEndpoint(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public override void Configure()
    {
        Post("/api/cars");
    }

    public override async Task HandleAsync(AddCarRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Make))
            AddError(r => r.Make, "Make is required.");
        if (string.IsNullOrWhiteSpace(req.Model))
            AddError(r => r.Model, "Model is required.");
        if (req.Year < 1886 || req.Year > DateTime.UtcNow.Year + 1)
            AddError(r => r.Year, "Year is invalid.");
        if (req.StockLevel < 0)
            AddError(r => r.StockLevel, "Stock level cannot be negative.");

        ThrowIfAnyErrors();

        var dealerId = User.GetDealerId();
        const string sql = """
            INSERT INTO Cars (DealerId, Make, Model, Year, StockLevel, CreatedAt)
            VALUES (@DealerId, @Make, @Model, @Year, @StockLevel, @CreatedAt);
            SELECT last_insert_rowid();
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        try
        {
            var carId = await connection.ExecuteScalarAsync<long>(sql, new
            {
                DealerId = dealerId,
                req.Make,
                req.Model,
                req.Year,
                req.StockLevel,
                CreatedAt = DateTime.UtcNow.ToString("O")
            });

            await Send.CreatedAtAsync<GetCarEndpoint>(
                new { CarId = (int)carId },
                new CarDto
                {
                    Id = (int)carId,
                    Make = req.Make,
                    Model = req.Model,
                    Year = req.Year,
                    StockLevel = req.StockLevel
                },
                cancellation: ct);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            ThrowError("Car already exists for this dealer (same make/model/year).", 409);
        }
    }
}
