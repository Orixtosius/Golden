namespace Sales.Domain;

public sealed record GoldTRYPriceSnapshot(decimal GoldPrice, DateTimeOffset RetrievedAt, string Source)
{
    public readonly Price PricePerGram = new (GoldPrice, "TRY");
}

