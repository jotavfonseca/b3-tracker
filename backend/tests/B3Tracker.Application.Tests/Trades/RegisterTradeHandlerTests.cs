using B3Tracker.Application.Abstractions;
using B3Tracker.Application.Common;
using B3Tracker.Application.Trades;
using B3Tracker.Domain.Assets;
using B3Tracker.Domain.Common;
using B3Tracker.Domain.Trades;

namespace B3Tracker.Application.Tests.Trades;

public sealed class RegisterTradeHandlerTests
{
    // 02:30 UTC de 11/03 ainda é 23:30 de 10/03 em São Paulo (UTC-3).
    private static readonly FixedTime LateNightInSaoPaulo = new(new DateTimeOffset(2026, 3, 11, 2, 30, 0, TimeSpan.Zero));

    private readonly Asset _asset = Asset.Create(Ticker.Create("PETR4"), AssetType.Stock);

    [Fact]
    public async Task Today_is_the_date_in_sao_paulo_not_in_utc()
    {
        var handler = new RegisterTradeHandler(new SingleAssetRepository(_asset), new NoOpUnitOfWork(), LateNightInSaoPaulo);

        await handler.HandleAsync(Command(new DateOnly(2026, 3, 10)), CancellationToken.None);
        var error = await Assert.ThrowsAsync<DomainValidationException>(
            () => handler.HandleAsync(Command(new DateOnly(2026, 3, 11)), CancellationToken.None));

        Assert.Equal("date", error.Field);
    }

    [Fact]
    public async Task Missing_asset_is_not_found_before_any_value_is_validated()
    {
        var handler = new RegisterTradeHandler(new SingleAssetRepository(null), new NoOpUnitOfWork(), LateNightInSaoPaulo);

        await Assert.ThrowsAsync<NotFoundException>(() => handler.HandleAsync(
            new RegisterTradeCommand(1, TradeType.Buy, new DateOnly(2026, 3, 10), 0, 0, -1), CancellationToken.None));
    }

    private static RegisterTradeCommand Command(DateOnly date) => new(1, TradeType.Buy, date, 10, 30, 0);

    private sealed class FixedTime(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private sealed class SingleAssetRepository(Asset? asset) : IAssetRepository
    {
        public Task<Asset?> GetByIdAsync(int id, CancellationToken ct) => Task.FromResult(asset);

        public Task<bool> ExistsAsync(Ticker ticker, CancellationToken ct) => throw new NotSupportedException();

        public Task AddAsync(Asset asset, CancellationToken ct) => throw new NotSupportedException();

        public Task<IReadOnlyList<Asset>> ListOrderedByTickerAsync(CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class NoOpUnitOfWork : IUnitOfWork
    {
        public Task SaveChangesAsync(CancellationToken ct) => Task.CompletedTask;
    }
}
