using B3Tracker.Application.Assets;
using Microsoft.AspNetCore.Http.HttpResults;

namespace B3Tracker.Api.Assets;

public static class AssetsEndpoints
{
    public static IEndpointRouteBuilder MapAssets(this IEndpointRouteBuilder app)
    {
        var assets = app.MapGroup("/assets").WithTags("Assets");
        assets.MapPost("", CreateAsync);
        assets.MapGet("", ListAsync);
        assets.MapGet("/{id:int}", GetAsync);
        return app;
    }

    private static async Task<Created<AssetResponse>> CreateAsync(
        CreateAssetRequest request, CreateAssetHandler handler, CancellationToken ct)
    {
        var asset = await handler.HandleAsync(new CreateAssetCommand(request.Ticker, request.Type), ct);
        return TypedResults.Created($"/assets/{asset.Id}", ToResponse(asset));
    }

    private static async Task<Ok<List<AssetResponse>>> ListAsync(ListAssetsHandler handler, CancellationToken ct) =>
        TypedResults.Ok((await handler.HandleAsync(ct)).Select(ToResponse).ToList());

    private static async Task<Ok<AssetResponse>> GetAsync(int id, GetAssetHandler handler, CancellationToken ct) =>
        TypedResults.Ok(ToResponse(await handler.HandleAsync(id, ct)));

    private static AssetResponse ToResponse(AssetDto asset) => new(asset.Id, asset.Ticker, asset.Type);
}
