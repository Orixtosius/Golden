using Microsoft.Extensions.Options;
using Sales.Application.Exceptions;
using Sales.Application.Pricing;
using Sales.Domain;
using Sales.Infrastructure.Pricing.Cache;
using Sales.Infrastructure.Pricing.Options;


namespace Sales.Infrastructure.Pricing;

public class CachedGoldPriceProvider : IGoldPriceProvider
{
    private readonly GoldPriceCache _cache;
    private readonly GoldPriceOptions _options;
    public CachedGoldPriceProvider(GoldPriceCache cache, IOptions<GoldPriceOptions> options)
    {
        _cache = cache;
        _options = options.Value;
    }

    public async Task<GoldTRYPriceSnapshot> GetLatestSellPrice(CancellationToken cancellationToken = default)
    {
        var snapshot = _cache.GetLatestSelling() ?? throw new GoldPriceUnavailableException();
        if (DateTimeOffset.UtcNow - snapshot.RetrievedAt >
            TimeSpan.FromSeconds(_options.StaleAfterSeconds))
            throw new GoldPriceUnavailableException();

        return snapshot;
    }

    public async Task<GoldTRYPriceSnapshot> GetLatestBuyPrice(CancellationToken cancellationToken = default)
    {
        var snapshot = _cache.GetLatestBuying() ?? throw new GoldPriceUnavailableException();
        if (DateTimeOffset.UtcNow - snapshot.RetrievedAt >
            TimeSpan.FromSeconds(_options.StaleAfterSeconds))
            throw new GoldPriceUnavailableException();

        return snapshot;
    }
}
