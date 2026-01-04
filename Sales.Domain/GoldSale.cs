using BuildingBlock.Domain;

namespace Sales.Domain;

public class GoldSale : Entity<Guid>
{
    public string BuyerName { get; private set; }
    public decimal Grams { get; private set; }
    public Price PricePerGram { get; private set; }
    public Price TotalPrice { get; private set; }
    public DateTime SoldAtUtc { get; private set; }

    private GoldSale() { }

    public GoldSale(string buyerName, decimal grams)
    {
        if (string.IsNullOrWhiteSpace(buyerName))
            throw new ArgumentNullException("Buyer name is required!");
        if (grams <= 0)
            throw new ArgumentException("Purchased grams must be positive!");
        BuyerName = buyerName;
        Grams = grams;
        PricePerGram = Price.CreateFixedPrice();
        TotalPrice = Price.Create(grams * PricePerGram.Value, Price.FixedCurrency);
        SoldAtUtc = DateTime.UtcNow;
    }

    public GoldSale(string buyerName, decimal grams, Price pricePerGram)
    {
        if (string.IsNullOrWhiteSpace(buyerName))
            throw new ArgumentNullException("Buyer name is required!");
        if (grams <= 0)
            throw new ArgumentException("Purchased grams must be positive!");
        BuyerName = buyerName;
        Grams = grams;
        PricePerGram = Price.CreateFixedPrice();
        TotalPrice = Price.Create(grams * pricePerGram.Value, Price.FixedCurrency);
        SoldAtUtc = DateTime.UtcNow;
    }
}
