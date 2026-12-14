using B3Tracker.Domain.Assets;

namespace B3Tracker.Api.Assets;

public record CreateAssetRequest(
    string Ticker,
    AssetType Type
);
