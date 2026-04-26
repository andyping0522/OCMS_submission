using Dapper;
using DealerStockApi.Data;
using DealerStockApi.Security;
using FastEndpoints;

namespace DealerStockApi.Features.Auth;

public sealed class RegisterDealerRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public sealed class RegisterDealerResponse
{
    public int DealerId { get; set; }
    public string Username { get; set; } = string.Empty;
}

public sealed class RegisterDealerEndpoint : Endpoint<RegisterDealerRequest, RegisterDealerResponse>
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public RegisterDealerEndpoint(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public override void Configure()
    {
        Post("/api/auth/register");
        AllowAnonymous();
    }

    public override async Task HandleAsync(RegisterDealerRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || req.Username.Length < 3)
        {
            AddError(r => r.Username, "Username must be at least 3 characters.");
        }

        if (string.IsNullOrWhiteSpace(req.Password) || req.Password.Length < 6)
        {
            AddError(r => r.Password, "Password must be at least 6 characters.");
        }

        ThrowIfAnyErrors();

        const string existsSql = "SELECT COUNT(1) FROM Dealers WHERE Username = @Username;";
        const string insertSql = """
            INSERT INTO Dealers (Username, PasswordHash, CreatedAt)
            VALUES (@Username, @PasswordHash, @CreatedAt);
            SELECT last_insert_rowid();
            """;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        var exists = await connection.ExecuteScalarAsync<long>(existsSql, new { req.Username });
        if (exists > 0)
        {
            ThrowError("Username is already taken.");
        }

        var dealerId = await connection.ExecuteScalarAsync<long>(
            insertSql,
            new
            {
                req.Username,
                PasswordHash = PasswordHasher.Hash(req.Password),
                CreatedAt = DateTime.UtcNow.ToString("O")
            });

        await Send.OkAsync(
            new RegisterDealerResponse
            {
                DealerId = (int)dealerId,
                Username = req.Username
            },
            ct);
    }
}
