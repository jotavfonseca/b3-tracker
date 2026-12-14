using B3Tracker.Application.Abstractions;
using B3Tracker.Application.Common;
using B3Tracker.Domain.Trades;

namespace B3Tracker.Application.Trades;

public sealed class ListTradesHandler(IAssetRepository assets)
{
    public async Task<IReadOnlyList<TradeDto>> HandleAsync(int assetId, CancellationToken ct)
    {
        var asset = await assets.GetByIdAsync(assetId, ct)
            ?? throw new NotFoundException($"Ativo {assetId} não encontrado.");
        return TradeTimeline.Order(asset.Trades).Select(TradeDto.From).ToList();
    }
}
