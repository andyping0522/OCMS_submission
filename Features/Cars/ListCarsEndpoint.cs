using Dapper;
using DealerStockApi.Data;
using DealerStockApi.Security;
using FastEndpoints;

namespace DealerStockApi.Features.Cars;

public sealed class ListCarsEndpoint : EndpointWithoutRequest<ListCarsResponse>
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public ListCarsEndpoint(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public override void Configure()
    {
        Get("/api/cars");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var dealerId = User.GetDealerId();
        const string sql = """
            SELECT Id, DealerId, Make, Model, Year, StockLevel
            FROM Cars
            WHERE DealerId = @DealerId
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        var rows = await connection.QueryAsync<CarRow>(sql, new { DealerId = dealerId });
        var response = new ListCarsResponse
        {
            Cars = rows.Select(car => new CarDto
            {
                Id = car.Id,
                Make = car.Make,
                Model = car.Model,
                Year = car.Year,
                StockLevel = car.StockLevel
            }).ToList()
        };

        await Send.OkAsync(response, ct);
    }
}
