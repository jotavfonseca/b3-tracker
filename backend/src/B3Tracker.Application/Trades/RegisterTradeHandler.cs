using B3Tracker.Application.Abstractions;
using B3Tracker.Application.Common;
using B3Tracker.Domain.Trades;

namespace B3Tracker.Application.Trades;

public sealed record RegisterTradeCommand(
    int AssetId, TradeType Type, DateOnly Date, decimal Quantity, decimal UnitPrice, decimal Fees);

public sealed class RegisterTradeHandler(IAssetRepository assets, IUnitOfWork unitOfWork, TimeProvider time)
{
    public async Task<TradeDto> HandleAsync(RegisterTradeCommand command, CancellationToken ct)
    {
        var asset = await assets.GetByIdAsync(command.AssetId, ct)
            ?? throw new NotFoundException($"Ativo {command.AssetId} não encontrado.");

        var trade = asset.RegisterTrade(
            command.Type,
            command.Date,
            Quantity.Create(command.Quantity),
            Money.Create(command.UnitPrice, "unitPrice"),
            Money.Create(command.Fees, "fees"),
            time.TodayInSaoPaulo());
        await unitOfWork.SaveChangesAsync(ct);
        return TradeDto.From(trade);
    }
}
