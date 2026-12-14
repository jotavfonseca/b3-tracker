using B3Tracker.Domain.Trades;

namespace B3Tracker.Application.Trades;

public sealed record TradeDto(int Id, TradeType Type, DateOnly Date, decimal Quantity, decimal UnitPrice, decimal Fees)
{
    public static TradeDto From(Trade trade) => new(
        trade.Id, trade.Type, trade.Date, trade.Quantity.Value, trade.UnitPrice.Amount, trade.Fees.Amount);
}
