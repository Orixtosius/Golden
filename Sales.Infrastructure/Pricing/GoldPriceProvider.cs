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

    public async Task<GoldTRYPriceSnapshot> GetLatestTRYPrice(CancellationToken cancellationToken = default)
    {
        var snapshot = _cache.GetLatest() ?? throw new GoldPriceUnavailableException();
        if (DateTimeOffset.UtcNow - snapshot.RetrievedAt >
            TimeSpan.FromSeconds(_options.StaleAfterSeconds))
            throw new GoldPriceUnavailableException();

        return snapshot;
    }
}
