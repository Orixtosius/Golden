namespace Sales.Infrastructure.Exceptions;

public class GoldPriceUnavailableException : Exception
{
    public GoldPriceUnavailableException() 
        : base("Gold price is currently unavailable.")
    {
    }
}
