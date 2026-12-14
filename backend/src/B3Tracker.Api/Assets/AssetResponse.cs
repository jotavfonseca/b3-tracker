using B3Tracker.Domain.Assets;

namespace B3Tracker.Api.Assets;

public record AssetResponse(
    int Id,
    string Ticker,
    AssetType Type
);

