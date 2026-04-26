using Dapper;
using DealerStockApi.Data;
using DealerStockApi.Security;
using FastEndpoints;

namespace DealerStockApi.Features.Cars;

public sealed class UpdateStockEndpoint : Endpoint<UpdateStockRequest, CarDto>
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public UpdateStockEndpoint(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public override void Configure()
    {
        Put("/api/cars/{carId:int}/stock");
    }

    public override async Task HandleAsync(UpdateStockRequest req, CancellationToken ct)
    {
        if (req.StockLevel < 0)
        {
            AddError(r => r.StockLevel, "Stock level cannot be negative.");
            ThrowIfAnyErrors();
        }

        var dealerId = User.GetDealerId();
        const string updateSql = """
            UPDATE Cars
            SET StockLevel = @StockLevel
            WHERE Id = @CarId AND DealerId = @DealerId;
            """;
        const string selectSql = """
            SELECT Id, DealerId, Make, Model, Year, StockLevel
            FROM Cars
            WHERE Id = @CarId AND DealerId = @DealerId;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        var updated = await connection.ExecuteAsync(updateSql, new { req.StockLevel, req.CarId, DealerId = dealerId });
        if (updated == 0)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        var car = await connection.QuerySingleAsync<CarRow>(selectSql, new { req.CarId, DealerId = dealerId });
        await Send.OkAsync(new CarDto
        {
            Id = car.Id,
            Make = car.Make,
            Model = car.Model,
            Year = car.Year,
            StockLevel = car.StockLevel
        }, ct);
    }
}
