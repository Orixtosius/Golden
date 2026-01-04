using Microsoft.EntityFrameworkCore;
using Npgsql;
using Sales.Infrastructure.Persistence;

namespace Sales.API.Extensions;

public static class ApplicationBuilderExtensions
{
    public static void ApplyMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SalesDbContext>();

        const int maxRetries = 10;
        var delay = TimeSpan.FromSeconds(3);

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                db.Database.Migrate();
                return;
            }
            catch (NpgsqlException) when (attempt < maxRetries)
            {
                Console.WriteLine(
                    $"Database not ready (attempt {attempt}/{maxRetries}). Retrying...");
                Thread.Sleep(delay);
            }
        }
    }
}
