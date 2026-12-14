using B3Tracker.Domain.Assets;
using B3Tracker.Domain.Trades;
using Microsoft.EntityFrameworkCore;

namespace B3Tracker.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<Trade> Trades => Set<Trade>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Asset>(e =>
        {
            e.Property(a => a.Ticker).HasMaxLength(12);
            e.HasIndex(a => a.Ticker).IsUnique();
            e.Property(a => a.Type).HasConversion<string>().HasMaxLength(10);
        });

        modelBuilder.Entity<Trade>(e =>
        {
            e.Property(t => t.Type).HasConversion<string>().HasMaxLength(10);
            e.Property(t => t.Quantity).HasPrecision(18, 6);
            e.Property(t => t.UnitPrice).HasPrecision(18, 6);
            e.Property(t => t.Fees).HasPrecision(18, 6);
        });
    }
}
