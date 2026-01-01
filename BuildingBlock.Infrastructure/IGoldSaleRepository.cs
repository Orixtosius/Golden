using Sales.Domain;

namespace BuildingBlock.Infrastructure;

public interface IGoldSaleRepository
{
    public Task AddAsync(GoldSale sale, CancellationToken cancellationToken);
}
