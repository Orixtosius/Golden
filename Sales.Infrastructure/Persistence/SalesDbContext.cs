using Microsoft.EntityFrameworkCore;
using Sales.Domain;

namespace Sales.Infrastructure.Persistence;

public sealed class SalesDbContext : DbContext
{
    public DbSet<GoldSale> GoldSales => Set<GoldSale>();
    public SalesDbContext(DbContextOptions<SalesDbContext> options)
    : base(options) { }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(SalesDbContext).Assembly);
    }
}