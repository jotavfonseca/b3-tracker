using B3Tracker.Application.Abstractions;
using B3Tracker.Application.Common;

namespace B3Tracker.Application.Assets;

public sealed class GetAssetHandler(IAssetRepository assets)
{
    public async Task<AssetDto> HandleAsync(int id, CancellationToken ct)
    {
        var asset = await assets.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Ativo {id} não encontrado.");
        return AssetDto.From(asset);
    }
}
