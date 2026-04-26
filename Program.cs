using DealerStockApi.Data;
using DealerStockApi.Security;
using FastEndpoints;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddFastEndpoints();
builder.Services.AddAuthorization();

var jwtConfig = builder.Configuration.GetSection("Jwt");
var signingKey = jwtConfig["SigningKey"] ?? throw new InvalidOperationException("Missing Jwt:SigningKey in configuration.");
var issuer = jwtConfig["Issuer"] ?? throw new InvalidOperationException("Missing Jwt:Issuer in configuration.");
var audience = jwtConfig["Audience"] ?? throw new InvalidOperationException("Missing Jwt:Audience in configuration.");

builder.Services
	.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			ValidIssuer = issuer,
			ValidAudience = audience,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey))
		};
	});

builder.Services.AddSingleton<SqliteConnectionFactory>();
builder.Services.AddSingleton<DbInitializer>();
builder.Services.AddSingleton<JwtTokenService>();

var app = builder.Build();

await app.Services.GetRequiredService<DbInitializer>().InitializeAsync();

app.UseAuthentication();
app.UseAuthorization();
app.UseFastEndpoints();

app.MapGet("/", () => Results.Ok(new { message = "Dealer stock API is running" }))
	.AllowAnonymous();

app.Run();
