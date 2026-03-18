using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Notification.Application.DependencyInjection;
using Notification.Infrastructure.Data;
using Notification.Infrastructure.DependencyInjection;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var gatewaySection = builder.Configuration.GetSection("ApiGateway");
var gatewayBasePath = gatewaySection["BasePath"];
var gatewayAllowedOrigins = gatewaySection.GetSection("AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices();

builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor
        | ForwardedHeaders.XForwardedProto
        | ForwardedHeaders.XForwardedHost;

    // Trust proxy headers from gateway environments (container/internal LB).
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

if (gatewayAllowedOrigins.Length > 0)
{
    builder.Services.AddCors(options =>
    {
        options.AddPolicy(
            "ApiGatewayCors",
            policy =>
            {
                policy.WithOrigins(gatewayAllowedOrigins).AllowAnyHeader().AllowAnyMethod();
            }
        );
    });
}

var app = builder.Build();

app.UseForwardedHeaders();

if (!string.IsNullOrWhiteSpace(gatewayBasePath))
{
    app.UsePathBase(gatewayBasePath);
}

if (gatewayAllowedOrigins.Length > 0)
{
    app.UseCors("ApiGatewayCors");
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "Notification System API";
        options.Theme = ScalarTheme.DeepSpace;
    });
}

app.UseAuthorization();
app.MapHealthChecks("/health");
app.MapControllers();

await app.RunAsync();
