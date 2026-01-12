using Sales.Domain;

namespace Sales.Application.Pricing;

public interface IGoldPriceProvider
{
    public Task<GoldTRYPriceSnapshot> GetLatestSellPrice(CancellationToken cancellationToken = default);
    public Task<GoldTRYPriceSnapshot> GetLatestBuyPrice(CancellationToken cancellationToken = default);
}
