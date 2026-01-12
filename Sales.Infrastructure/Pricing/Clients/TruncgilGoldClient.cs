using Sales.Domain;
using Sales.Infrastructure.Exceptions;
using System.Globalization;
using System.Text.Json;

namespace Sales.Infrastructure.Pricing.Clients;

public sealed class TruncgilGoldClient
{
    private readonly HttpClient _httpClient;
    private const string Endpoint = "https://finans.truncgil.com/v4/today.json";
    private const string CurrencyKey = "GRA";
    private const string SellKey = "Selling";
    private const string BuyKey = "Buying";
    public TruncgilGoldClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<GoldTRYPriceSnapshot> FetchSellingAsync(CancellationToken cancellationToken)
    {
        var gramGold = await FetchCurrentAsync(cancellationToken);

        var price = gramGold.GetProperty(SellKey).GetDecimal();

        return new GoldTRYPriceSnapshot(price, DateTimeOffset.UtcNow, "Truncgil");
    }
    public async Task<GoldTRYPriceSnapshot> FetchBuyingAsync(CancellationToken cancellationToken)
    {
        var gramGold = await FetchCurrentAsync(cancellationToken);

        var price = gramGold.GetProperty(BuyKey).GetDecimal();

        return new GoldTRYPriceSnapshot(price, DateTimeOffset.UtcNow, "Truncgil");
    }
    public async Task<JsonElement> FetchCurrentAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(Endpoint, cancellationToken);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        var root = JsonDocument.Parse(json).RootElement;

        if (!root.TryGetProperty(CurrencyKey, out var gramGold))
            throw new ExternalGoldApiException("Gold price field not found");

        return gramGold;
    }
}
