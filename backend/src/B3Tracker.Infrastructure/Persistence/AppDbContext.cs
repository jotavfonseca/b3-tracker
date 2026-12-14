using B3Tracker.Domain.Assets;
using Microsoft.EntityFrameworkCore;

namespace B3Tracker.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Só o agregado tem DbSet: operações entram e saem pelo Asset, que aplica a regra de quantidade.
    public DbSet<Asset> Assets => Set<Asset>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
