using Sales.Domain;

namespace Sales.Infrastructure.Pricing.Cache;

public sealed class GoldPriceCache
{
    private GoldTRYPriceSnapshot? _latestSelling;
    private GoldTRYPriceSnapshot? _latestBuying;
    private readonly object _lockSelling = new();
    private readonly object _lockBuying = new();

    public void UpdateSelling(GoldTRYPriceSnapshot snapshot)
    {
        lock (_lockSelling)
        {
            _latestSelling = snapshot;
        }
    }
    public void UpdateBuying(GoldTRYPriceSnapshot snapshot)
    {
        lock (_lockBuying)
        {
            _latestBuying = snapshot;
        }
    }

    public GoldTRYPriceSnapshot? GetLatestSelling()
    {
        lock (_lockSelling)
        {
            return _latestSelling;
        }
    }
    public GoldTRYPriceSnapshot? GetLatestBuying()
    {
        lock (_lockBuying)
        {
            return _latestBuying;
        }
    }
}
