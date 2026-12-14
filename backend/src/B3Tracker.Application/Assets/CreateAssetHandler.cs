using B3Tracker.Application.Abstractions;
using B3Tracker.Application.Common;
using B3Tracker.Domain.Assets;

namespace B3Tracker.Application.Assets;

public sealed record CreateAssetCommand(string? Ticker, AssetType Type);

public sealed class CreateAssetHandler(IAssetRepository assets, IUnitOfWork unitOfWork)
{
    public async Task<AssetDto> HandleAsync(CreateAssetCommand command, CancellationToken ct)
    {
        var asset = Asset.Create(Ticker.Create(command.Ticker), command.Type);
        if (await assets.ExistsAsync(asset.Ticker, ct))
        {
            throw new ConflictException($"O ativo {asset.Ticker} já está cadastrado.");
        }

        await assets.AddAsync(asset, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return AssetDto.From(asset);
    }
}
