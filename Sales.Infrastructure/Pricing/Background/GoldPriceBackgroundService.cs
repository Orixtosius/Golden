using Microsoft.Extensions.Logging;
using Sales.Infrastructure.Pricing.Cache;
using Sales.Infrastructure.Pricing.Clients;
using Sales.Infrastructure.Pricing.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Sales.Infrastructure.Pricing.Background;

public sealed class GoldPriceBackgroundService : BackgroundService
{
    private readonly TruncgilGoldClient _client;
    private readonly GoldPriceCache _cache;
    private readonly GoldPriceOptions _options;
    private readonly ILogger<GoldPriceBackgroundService> _logger;

    public GoldPriceBackgroundService(
        TruncgilGoldClient client, GoldPriceCache cache,
        IOptions<GoldPriceOptions> options, ILogger<GoldPriceBackgroundService> logger)
    {
        _client = client;
        _cache = cache;
        _options = options.Value;
        _logger = logger;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var delay = TimeSpan.FromSeconds(_options.RefreshIntervalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var snapshot = await _client.FetchCurrentAsync(stoppingToken);
                _cache.Update(snapshot);

                _logger.LogInformation(
                    "Gold price updated: {Price} TRY/g",
                    snapshot.GoldPrice);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to refresh gold price");
            }

            await Task.Delay(delay, stoppingToken);
        }
    }
}
