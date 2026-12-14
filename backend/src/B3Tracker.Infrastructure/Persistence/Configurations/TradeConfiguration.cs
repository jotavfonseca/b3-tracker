using B3Tracker.Domain.Trades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace B3Tracker.Infrastructure.Persistence.Configurations;

internal sealed class TradeConfiguration : IEntityTypeConfiguration<Trade>
{
    public void Configure(EntityTypeBuilder<Trade> builder)
    {
        builder.Property(t => t.Type).HasConversion<string>().HasMaxLength(10);
        builder.Property(t => t.Quantity).HasPrecision(18, 6);
        builder.Property(t => t.UnitPrice).HasPrecision(18, 6);
        builder.Property(t => t.Fees).HasPrecision(18, 6);
    }
}
