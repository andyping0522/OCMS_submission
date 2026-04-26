using Dapper;
using DealerStockApi.Data;
using DealerStockApi.Security;
using FastEndpoints;

namespace DealerStockApi.Features.Cars;

public sealed class GetCarEndpoint : Endpoint<GetCarRequest, CarDto>
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public GetCarEndpoint(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public override void Configure()
    {
        Get("/api/cars/{carId:int}");
    }

    public override async Task HandleAsync(GetCarRequest req, CancellationToken ct)
    {
        var dealerId = User.GetDealerId();
        const string sql = """
            SELECT Id, DealerId, Make, Model, Year, StockLevel
            FROM Cars
            WHERE Id = @CarId AND DealerId = @DealerId;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        var car = await connection.QuerySingleOrDefaultAsync<CarRow>(sql, new { req.CarId, DealerId = dealerId });
        if (car is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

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
