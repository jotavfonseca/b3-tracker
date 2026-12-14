using System.Text.Json.Serialization;
using B3Tracker.Domain.Trades;

namespace B3Tracker.Api.Trades;

// JsonRequired: sem ele, um campo ausente viraria o valor padrão (Buy, 01/01/0001, 0) em vez de 400.
public record RegisterTradeRequest(
    [property: JsonRequired] TradeType Type,
    [property: JsonRequired] DateOnly Date,
    [property: JsonRequired] decimal Quantity,
    [property: JsonRequired] decimal UnitPrice,
    decimal Fees = 0
);
