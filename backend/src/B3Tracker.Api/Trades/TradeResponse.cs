using B3Tracker.Domain.Trades;

namespace B3Tracker.Api.Trades;

public record TradeResponse(
    int Id,
    TradeType Type,
    DateOnly Date,
    decimal Quantity,
    decimal UnitPrice,
    decimal Fees
);
