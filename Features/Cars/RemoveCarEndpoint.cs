using Dapper;
using DealerStockApi.Data;
using DealerStockApi.Security;
using FastEndpoints;

namespace DealerStockApi.Features.Cars;

public sealed class RemoveCarEndpoint : Endpoint<RemoveCarRequest>
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public RemoveCarEndpoint(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public override void Configure()
    {
        Delete("/api/cars/{carId:int}");
    }

    public override async Task HandleAsync(RemoveCarRequest req, CancellationToken ct)
    {
        var dealerId = User.GetDealerId();
        const string sql = "DELETE FROM Cars WHERE Id = @CarId AND DealerId = @DealerId;";

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);
        var affected = await connection.ExecuteAsync(sql, new { req.CarId, DealerId = dealerId });

        if (affected == 0)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
