namespace Sales.Infrastructure.Pricing.Options;

public sealed class GoldPriceOptions
{
    public int RefreshIntervalSeconds { get; init; }
    public int StaleAfterSeconds { get; init; }
}
