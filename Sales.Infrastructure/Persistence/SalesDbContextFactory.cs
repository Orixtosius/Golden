using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Sales.Infrastructure.Persistence;

public sealed class SalesDbContextFactory : IDesignTimeDbContextFactory<SalesDbContext>
{
    public SalesDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SalesDbContext>();

        optionsBuilder.UseNpgsql(
            "Host=postgres;Port=5432;Database=golden;Username=postgres;Password=postgres");

        return new SalesDbContext(optionsBuilder.Options);
    }
}
