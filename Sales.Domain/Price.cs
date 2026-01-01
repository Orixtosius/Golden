using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Domain
{
    public sealed class Price(decimal value, string currency)
    {
        public const decimal FixedPrice = 6000m;
        public const string FixedCurrency = "TL";
        public decimal Value { get; private set; } = value;
        public string Currency { get; private set; } = currency;
        public static Price CreateFixedPrice() => new(FixedPrice, FixedCurrency);
        public static Price Create(decimal price, string currency) => new(price, currency);
    }
}
