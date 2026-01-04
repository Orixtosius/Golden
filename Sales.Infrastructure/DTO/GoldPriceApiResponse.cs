using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Infrastructure.DTO
{
    internal sealed class GoldPriceApiResponse
    {
        public string Symbol { get; init; } = default!;
        public decimal Price { get; init; } = decimal.Zero;
        public string Currency { get; init; } = "TRY";
        public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.Now;
    }
}
