using B3Tracker.Domain.Assets;

namespace B3Tracker.Application.Abstractions;

public interface IAssetRepository
{
    Task<bool> ExistsAsync(Ticker ticker, CancellationToken ct);
    Task AddAsync(Asset asset, CancellationToken ct);
    Task<IReadOnlyList<Asset>> ListOrderedByTickerAsync(CancellationToken ct);
    Task<Asset?> GetByIdAsync(int id, CancellationToken ct);
}
