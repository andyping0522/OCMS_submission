using Dapper;
using DealerStockApi.Data;
using DealerStockApi.Security;
using FastEndpoints;

namespace DealerStockApi.Features.Auth;

public sealed class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public sealed class LoginResponse
{
    public string AccessToken { get; set; } = string.Empty;
}

internal sealed class DealerAuthRow
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}

public sealed class LoginEndpoint : Endpoint<LoginRequest, LoginResponse>
{
    private readonly SqliteConnectionFactory _connectionFactory;
    private readonly JwtTokenService _jwtTokenService;

    public LoginEndpoint(SqliteConnectionFactory connectionFactory, JwtTokenService jwtTokenService)
    {
        _connectionFactory = connectionFactory;
        _jwtTokenService = jwtTokenService;
    }

    public override void Configure()
    {
        Post("/api/auth/login");
        AllowAnonymous();
    }

    public override async Task HandleAsync(LoginRequest req, CancellationToken ct)
    {
        const string sql = "SELECT Id, Username, PasswordHash FROM Dealers WHERE Username = @Username;";

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        var dealer = await connection.QuerySingleOrDefaultAsync<DealerAuthRow>(sql, new { req.Username });
        if (dealer is null || !string.Equals(dealer.PasswordHash, PasswordHasher.Hash(req.Password), StringComparison.Ordinal))
        {
            ThrowError("Invalid username or password.");
        }

        var token = _jwtTokenService.CreateToken(dealer.Id, dealer.Username);
        await Send.OkAsync(new LoginResponse { AccessToken = token }, ct);
    }
}
