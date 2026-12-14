using B3Tracker.Application.Abstractions;

namespace B3Tracker.Application.Assets;

public sealed class ListAssetsHandler(IAssetRepository assets)
{
    public async Task<IReadOnlyList<AssetDto>> HandleAsync(CancellationToken ct) =>
        (await assets.ListOrderedByTickerAsync(ct)).Select(AssetDto.From).ToList();
}
