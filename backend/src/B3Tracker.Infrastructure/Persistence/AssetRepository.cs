using B3Tracker.Application.Abstractions;
using B3Tracker.Domain.Assets;
using Microsoft.EntityFrameworkCore;

namespace B3Tracker.Infrastructure.Persistence;

internal sealed class AssetRepository(AppDbContext db) : IAssetRepository
{
    public Task<bool> ExistsAsync(Ticker ticker, CancellationToken ct) =>
        db.Assets.AnyAsync(a => a.Ticker == ticker, ct);

    public async Task AddAsync(Asset asset, CancellationToken ct) => await db.Assets.AddAsync(asset, ct);

    public async Task<IReadOnlyList<Asset>> ListOrderedByTickerAsync(CancellationToken ct) =>
        await db.Assets.AsNoTracking().OrderBy(a => a.Ticker).ToListAsync(ct);

    public Task<Asset?> GetByIdAsync(int id, CancellationToken ct) =>
        db.Assets.Include(a => a.Trades).FirstOrDefaultAsync(a => a.Id == id, ct);
}
