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
                await RefreshPricesAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // normal shutdown
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to refresh gold prices.");
            }

            await Task.Delay(delay, stoppingToken);
        }
    }
    private async Task RefreshPricesAsync(CancellationToken ct)
    {
        var buyingTask = _client.FetchBuyingAsync(ct);
        var sellingTask = _client.FetchSellingAsync(ct);

        await Task.WhenAll(buyingTask, sellingTask);

        _cache.UpdateBuying(buyingTask.Result);
        _cache.UpdateSelling(sellingTask.Result);
    }
}
