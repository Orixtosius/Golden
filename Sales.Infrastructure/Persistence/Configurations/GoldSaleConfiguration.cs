using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sales.Domain;

public sealed class GoldSaleConfiguration : IEntityTypeConfiguration<GoldSale>
{
    public void Configure(EntityTypeBuilder<GoldSale> builder)
    {
        builder.ToTable("gold_sales");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.BuyerName)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(x => x.Grams)
               .IsRequired()
               .HasPrecision(18, 2);

        builder.OwnsOne(x => x.PricePerGram, money =>
        {
            money.Property(p => p.Value)
                 .HasColumnName("price_per_gram_amount")
                 .HasColumnType("numeric(18,2)")
                 .IsRequired();

            money.Property(m => m.Currency)
                 .HasColumnName("price_per_gram_currency")
                 .HasMaxLength(3)
                 .IsRequired();
        });

        builder.OwnsOne(x => x.TotalPrice, money =>
        {
            money.Property(p => p.Value)
                 .HasColumnName("total_price")
                 .HasColumnType("numeric(18,2)")
                 .IsRequired();

            money.Property(m => m.Currency)
                 .HasColumnName("total_price_currency")
                 .HasMaxLength(3)
                 .IsRequired();
        });

        builder.Property(x => x.SoldAtUtc)
               .IsRequired();
    }
}
