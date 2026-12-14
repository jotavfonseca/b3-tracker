using B3Tracker.Application.Abstractions;
using B3Tracker.Application.Assets;
using B3Tracker.Application.Common;
using B3Tracker.Domain.Assets;

namespace B3Tracker.Application.Tests.Assets;

public sealed class CreateAssetHandlerTests
{
    private readonly FakeAssetRepository _assets = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    [Fact]
    public async Task Creates_the_asset_with_the_normalized_ticker_and_saves()
    {
        var handler = new CreateAssetHandler(_assets, _unitOfWork);

        var created = await handler.HandleAsync(new CreateAssetCommand(" petr4 ", AssetType.Stock), CancellationToken.None);

        Assert.Equal("PETR4", created.Ticker);
        Assert.Single(_assets.Added);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Throws_conflict_without_saving_when_the_ticker_already_exists()
    {
        _assets.Existing.Add(Ticker.Create("PETR4"));
        var handler = new CreateAssetHandler(_assets, _unitOfWork);

        await Assert.ThrowsAsync<ConflictException>(
            () => handler.HandleAsync(new CreateAssetCommand("petr4", AssetType.Stock), CancellationToken.None));
        Assert.Empty(_assets.Added);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private sealed class FakeAssetRepository : IAssetRepository
    {
        public HashSet<Ticker> Existing { get; } = [];
        public List<Asset> Added { get; } = [];

        public Task<bool> ExistsAsync(Ticker ticker, CancellationToken ct) => Task.FromResult(Existing.Contains(ticker));

        public Task AddAsync(Asset asset, CancellationToken ct)
        {
            Added.Add(asset);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Asset>> ListOrderedByTickerAsync(CancellationToken ct) => throw new NotSupportedException();

        public Task<Asset?> GetByIdAsync(int id, CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveCount { get; private set; }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            SaveCount++;
            return Task.CompletedTask;
        }
    }
}
