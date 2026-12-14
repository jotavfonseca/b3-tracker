using System.Text.Json.Serialization;
using B3Tracker.Domain.Assets;

namespace B3Tracker.Api.Assets;

public record CreateAssetRequest(
    string? Ticker,
    // Sem o atributo, um tipo ausente viraria Stock (o valor padrão do enum).
    [property: JsonRequired] AssetType Type
);
