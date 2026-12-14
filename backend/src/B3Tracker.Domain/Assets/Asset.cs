using B3Tracker.Domain.Common;
using B3Tracker.Domain.Trades;

namespace B3Tracker.Domain.Assets;

public sealed class Asset
{
    private readonly List<Trade> _trades = [];

    // Usado só pelo EF Core ao materializar do banco.
    private Asset() => Ticker = null!;

    private Asset(Ticker ticker, AssetType type)
    {
        Ticker = ticker;
        Type = type;
    }

    public int Id { get; private set; }
    public Ticker Ticker { get; private set; }
    public AssetType Type { get; private set; }
    public IReadOnlyCollection<Trade> Trades => _trades.AsReadOnly();

    public static Asset Create(Ticker ticker, AssetType type)
    {
        if (!Enum.IsDefined(type))
        {
            throw new DomainValidationException(
                "type", $"Tipo de ativo desconhecido. Use {string.Join(", ", Enum.GetNames<AssetType>())}.");
        }

        return new Asset(ticker, type);
    }
}
