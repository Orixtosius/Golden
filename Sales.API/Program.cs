using Microsoft.EntityFrameworkCore;
using Sales.API.Extensions;
using Sales.Application;
using Sales.Application.Pricing;
using Sales.Infrastructure;
using Sales.Infrastructure.Persistence;
using Sales.Infrastructure.Pricing;
using Sales.Infrastructure.Pricing.Cache;
using Sales.Infrastructure.Pricing.Options;
using Sales.Infrastructure.Pricing.Clients;
using Sales.Infrastructure.Pricing.Background;


var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();

builder.Services.Configure<GoldPriceOptions>(
    builder.Configuration.GetSection("GoldPrice"));

builder.Services.AddSingleton<GoldPriceCache>();

builder.Services.AddHttpClient<TruncgilGoldClient>();

builder.Services.AddSingleton<IGoldPriceProvider, CachedGoldPriceProvider>();

builder.Services.AddHostedService<GoldPriceBackgroundService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSalesApplication();

builder.Services.AddSalesInfrastructure(builder.Configuration);

builder.Services.AddDbContext<SalesDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("GoldenDb"),
        npgsql => npgsql.EnableRetryOnFailure());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.ApplyMigrations();
}

app.MapControllers();

app.Run();