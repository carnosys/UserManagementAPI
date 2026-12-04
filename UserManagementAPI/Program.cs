using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using UserManagementAPI.Endpoints;
using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddValidation();
builder.Services.AddSingleton<IUserService, InMemoryUserService>();

var jwtConfiguration = builder.Configuration.GetSection("Authentication:Jwt");
var authority = jwtConfiguration["Authority"];
var audience = jwtConfiguration["Audience"];
var issuer = jwtConfiguration["Issuer"];
var configuredSigningKey = jwtConfiguration["SigningKey"];
var signingKey = string.IsNullOrWhiteSpace(configuredSigningKey) ? null : configuredSigningKey;
authority = string.IsNullOrWhiteSpace(authority) ? null : authority;
audience = string.IsNullOrWhiteSpace(audience) ? null : audience;
issuer = string.IsNullOrWhiteSpace(issuer) ? null : issuer;

if (string.IsNullOrWhiteSpace(audience))
{
    throw new InvalidOperationException("Configure Authentication:Jwt:Audience before starting the API.");
}

if (authority is not null && signingKey is not null)
{
    throw new InvalidOperationException(
        "Configure either Authentication:Jwt:Authority or Authentication:Jwt:SigningKey, not both.");
}

if (authority is null && (issuer is null || signingKey is null))
{
    throw new InvalidOperationException(
        "Configure an Authentication:Jwt:Authority, or configure Authentication:Jwt:Issuer and SigningKey.");
}

if (signingKey is not null && Encoding.UTF8.GetByteCount(signingKey) < 32)
{
    throw new InvalidOperationException("Authentication:Jwt:SigningKey must be at least 32 bytes.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Audience = audience;
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();

        if (authority is not null)
        {
            options.Authority = authority;
        }
        else if (issuer is not null && signingKey is not null)
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = issuer,
                ValidateAudience = true,
                ValidAudience = audience,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
            };
        }
    });
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestResponseLoggingMiddleware>();
app.UseStatusCodePages();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/health", () => TypedResults.Ok(new HealthResponse("Healthy")))
    .WithName("GetHealth")
    .WithSummary("Check API health")
    .WithDescription("Returns the current health status of the API.")
    .Produces<HealthResponse>(StatusCodes.Status200OK);

app.MapUserEndpoints();

app.Run();

/// <summary>Represents the API health status.</summary>
public sealed record HealthResponse(string Status);
