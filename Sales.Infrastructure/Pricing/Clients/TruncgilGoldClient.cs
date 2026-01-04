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
    private const string FunctionKey = "Selling";
    public TruncgilGoldClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<GoldTRYPriceSnapshot> FetchCurrentAsync(
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(Endpoint, cancellationToken);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        var root = JsonDocument.Parse(json).RootElement;

        if (!root.TryGetProperty(CurrencyKey, out var gramGold))
            throw new ExternalGoldApiException("Gold price field not found");

        var price = gramGold.GetProperty(FunctionKey).GetDecimal();

        return new GoldTRYPriceSnapshot(price, DateTimeOffset.UtcNow, "Truncgil");
    }
}
