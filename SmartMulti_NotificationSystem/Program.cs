using Microsoft.EntityFrameworkCore;
using Notification.Application.DependencyInjection;
using Notification.Infrastructure.Data;
using Notification.Infrastructure.DependencyInjection;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices();

builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();

var app = builder.Build();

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