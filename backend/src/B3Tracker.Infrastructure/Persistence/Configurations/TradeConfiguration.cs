using B3Tracker.Domain.Trades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace B3Tracker.Infrastructure.Persistence.Configurations;

internal sealed class TradeConfiguration : IEntityTypeConfiguration<Trade>
{
    public void Configure(EntityTypeBuilder<Trade> builder)
    {
        // Sem DbSet<Trade>, o nome da tabela precisa ser explícito.
        builder.ToTable("Trades");
        builder.Property(t => t.Type).HasConversion<string>().HasMaxLength(10);
        builder.Property(t => t.Quantity)
            .HasConversion(quantity => quantity.Value, value => Quantity.Create(value))
            .HasPrecision(18, 6);
        builder.Property(t => t.UnitPrice)
            .HasConversion(money => money.Amount, value => Money.Create(value, "unitPrice"))
            .HasPrecision(18, 6);
        builder.Property(t => t.Fees)
            .HasConversion(money => money.Amount, value => Money.Create(value, "fees"))
            .HasPrecision(18, 6);
    }
}
