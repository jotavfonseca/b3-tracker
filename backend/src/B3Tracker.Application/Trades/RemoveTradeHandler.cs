using B3Tracker.Application.Abstractions;
using B3Tracker.Application.Common;

namespace B3Tracker.Application.Trades;

public sealed class RemoveTradeHandler(IAssetRepository assets, IUnitOfWork unitOfWork)
{
    public async Task HandleAsync(int assetId, int tradeId, CancellationToken ct)
    {
        var asset = await assets.GetByIdAsync(assetId, ct)
            ?? throw new NotFoundException($"Ativo {assetId} não encontrado.");
        if (asset.Trades.All(t => t.Id != tradeId))
        {
            throw new NotFoundException($"Operação {tradeId} não encontrada no ativo {asset.Ticker}.");
        }

        asset.RemoveTrade(tradeId);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
