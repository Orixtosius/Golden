using BuildingBlock.Application;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Sales.API.Extensions;
using Sales.Application;
using Sales.Application.Buying;
using Sales.Application.Pricing;
using Sales.Application.Selling;
using Sales.Infrastructure;
using Sales.Infrastructure.Exceptions;
using Sales.Infrastructure.Persistence;
using Sales.Infrastructure.Pricing;
using Sales.Infrastructure.Pricing.Background;
using Sales.Infrastructure.Pricing.Cache;
using Sales.Infrastructure.Pricing.Clients;
using Sales.Infrastructure.Pricing.Options;


var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();

builder.Services.Configure<GoldPriceOptions>(
    builder.Configuration.GetSection("GoldPrice"));

builder.Services.AddSingleton<GoldPriceCache>();

builder.Services.AddHttpClient<TruncgilGoldClient>();

builder.Services.AddSingleton<IGoldPriceProvider, CachedGoldPriceProvider>();

builder.Services.AddScoped<ICommandHandler<SellGoldCommand, Guid>, SellGoldCommandHandler>();
builder.Services.AddScoped<ICommandHandler<BuyGoldCommand, Guid>, BuyGoldCommandHandler>();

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

app.UseExceptionHandler(builder =>
{
    builder.Run(async context =>
    {
        if (context.Features.Get<IExceptionHandlerFeature>()?.Error is GoldPriceUnavailableException)
        {
            context.Response.StatusCode = 503;
            await context.Response.WriteAsync("GoldPriceUnavailable");
        }
    });
});

app.MapControllers();

app.Run();