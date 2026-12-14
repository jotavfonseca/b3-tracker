using B3Tracker.Domain.Assets;

namespace B3Tracker.Application.Assets;

public sealed record AssetDto(int Id, string Ticker, AssetType Type)
{
    public static AssetDto From(Asset asset) => new(asset.Id, asset.Ticker.Value, asset.Type);
}
