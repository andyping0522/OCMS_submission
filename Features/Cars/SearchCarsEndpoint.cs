using Dapper;
using DealerStockApi.Data;
using DealerStockApi.Security;
using FastEndpoints;

namespace DealerStockApi.Features.Cars;

public sealed class SearchCarsEndpoint : Endpoint<SearchCarsRequest, ListCarsResponse>
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public SearchCarsEndpoint(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public override void Configure()
    {
        Get("/api/cars/search");
    }

    public override async Task HandleAsync(SearchCarsRequest req, CancellationToken ct)
    {
        var dealerId = User.GetDealerId();
        const string sql = """
            SELECT Id, DealerId, Make, Model, Year, StockLevel
            FROM Cars
            WHERE DealerId = @DealerId
              AND (@Make IS NULL OR LOWER(Make) LIKE '%' || LOWER(@Make) || '%')
              AND (@Model IS NULL OR LOWER(Model) LIKE '%' || LOWER(@Model) || '%')
            ORDER BY Make, Model, Year;
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        var rows = await connection.QueryAsync<CarRow>(sql, new
        {
            DealerId = dealerId,
            Make = string.IsNullOrWhiteSpace(req.Make) ? null : req.Make.Trim(),
            Model = string.IsNullOrWhiteSpace(req.Model) ? null : req.Model.Trim()
        });

        await Send.OkAsync(new ListCarsResponse
        {
            Cars = rows.Select(car => new CarDto
            {
                Id = car.Id,
                Make = car.Make,
                Model = car.Model,
                Year = car.Year,
                StockLevel = car.StockLevel
            }).ToList()
        }, ct);
    }
}
