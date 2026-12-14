using B3Tracker.Application.Trades;
using Microsoft.AspNetCore.Http.HttpResults;

namespace B3Tracker.Api.Trades;

public static class TradesEndpoints
{
    public static IEndpointRouteBuilder MapTrades(this IEndpointRouteBuilder app)
    {
        // Aninhadas no ativo porque a operação faz parte do agregado.
        var trades = app.MapGroup("/assets/{assetId:int}/trades").WithTags("Trades");
        trades.MapPost("", RegisterAsync);
        trades.MapGet("", ListAsync);
        trades.MapDelete("/{tradeId:int}", RemoveAsync);
        return app;
    }

    private static async Task<Created<TradeResponse>> RegisterAsync(
        int assetId, RegisterTradeRequest request, RegisterTradeHandler handler, CancellationToken ct)
    {
        var trade = await handler.HandleAsync(
            new RegisterTradeCommand(
                assetId, request.Type, request.Date, request.Quantity, request.UnitPrice, request.Fees),
            ct);
        return TypedResults.Created($"/assets/{assetId}/trades/{trade.Id}", ToResponse(trade));
    }

    private static async Task<Ok<List<TradeResponse>>> ListAsync(
        int assetId, ListTradesHandler handler, CancellationToken ct) =>
        TypedResults.Ok((await handler.HandleAsync(assetId, ct)).Select(ToResponse).ToList());

    private static async Task<NoContent> RemoveAsync(
        int assetId, int tradeId, RemoveTradeHandler handler, CancellationToken ct)
    {
        await handler.HandleAsync(assetId, tradeId, ct);
        return TypedResults.NoContent();
    }

    private static TradeResponse ToResponse(TradeDto trade) =>
        new(trade.Id, trade.Type, trade.Date, trade.Quantity, trade.UnitPrice, trade.Fees);
}
