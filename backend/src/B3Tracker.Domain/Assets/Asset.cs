using B3Tracker.Domain.Trades;

namespace B3Tracker.Domain.Assets;

public class Asset
{
    public int Id { get; set; }
    public required string Ticker { get; set; }
    public AssetType Type { get; set; }
    public List<Trade> Trades { get; set; } = new List<Trade>();
}
