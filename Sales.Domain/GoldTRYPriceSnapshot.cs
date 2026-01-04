using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Domain
{
    public sealed record GoldTRYPriceSnapshot(decimal GoldPrice, DateTimeOffset RetrievedAt, string Source)
    {
        public readonly Price PricePerGram = new (GoldPrice, "TRY");
    }
    
}
