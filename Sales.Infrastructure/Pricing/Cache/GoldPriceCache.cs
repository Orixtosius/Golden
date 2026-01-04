using Sales.Domain;

namespace Sales.Infrastructure.Pricing.Cache
{
    public sealed class GoldPriceCache
    {
        private GoldTRYPriceSnapshot? _latest;
        private readonly object _lock = new();

        public void Update(GoldTRYPriceSnapshot snapshot)
        {
            lock (_lock)
            {
                _latest = snapshot;
            }
        }

        public GoldTRYPriceSnapshot? GetLatest()
        {
            lock (_lock)
            {
                return _latest;
            }
        }
    }
}
