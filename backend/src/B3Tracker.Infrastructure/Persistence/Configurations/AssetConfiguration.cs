using B3Tracker.Domain.Assets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace B3Tracker.Infrastructure.Persistence.Configurations;

internal sealed class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        builder.Property(a => a.Ticker)
            .HasConversion(ticker => ticker.Value, value => Ticker.Create(value))
            .HasMaxLength(12);
        builder.HasIndex(a => a.Ticker).IsUnique();
        builder.Property(a => a.Type).HasConversion<string>().HasMaxLength(10);
        builder.Navigation(a => a.Trades).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
