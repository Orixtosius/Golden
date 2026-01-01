using Microsoft.EntityFrameworkCore;
using Sales.Application;
using Sales.Infrastructure;
using Sales.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSalesApplication();

builder.Services.AddSalesInfrastructure(builder.Configuration);

builder.Services.AddDbContext<SalesDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("golden"),
        npgsql => npgsql.EnableRetryOnFailure());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SalesDbContext>();

    const int maxRetries = 10;
    var delay = TimeSpan.FromSeconds(3);

    for (int attempt = 1; attempt <= maxRetries; attempt++)
    {
        try
        {
            db.Database.Migrate();
            break; // success
        }
        catch (Npgsql.NpgsqlException ex) when (attempt < maxRetries)
        {
            Console.WriteLine(
                $"Database not ready (attempt {attempt}/{maxRetries}). Retrying in {delay.TotalSeconds}s...");
            Thread.Sleep(delay);
        }
    }
}

app.MapPost("/sales", async (
    SellGoldCommand command,
    SellGoldCommandHandler handler,
    CancellationToken cancellationToken) =>
{
    var id = await handler.Handle(command, cancellationToken);
    return Results.Created($"/sales/{id}", id);
});

app.Run();