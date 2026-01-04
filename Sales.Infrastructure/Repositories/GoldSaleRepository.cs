using BuildingBlock.Infrastructure;
using Sales.Domain;
using Sales.Infrastructure.Persistence;

namespace Sales.Infrastructure.Repository;

public sealed class GoldSaleRepository : IGoldSaleRepository
{
    private readonly SalesDbContext _context;
    public GoldSaleRepository(SalesDbContext context)
    {
        _context = context;
    }
    public async Task AddAsync(GoldSale sale, CancellationToken cancellationToken)
    {
        await _context.AddAsync(sale, cancellationToken);
    }
}
