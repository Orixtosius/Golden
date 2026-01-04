using Sales.Domain;

namespace Sales.Application.Pricing;

public interface IGoldPriceProvider
{
    public Task<GoldTRYPriceSnapshot> GetLatestTRYPrice(CancellationToken cancellationToken = default);
}
