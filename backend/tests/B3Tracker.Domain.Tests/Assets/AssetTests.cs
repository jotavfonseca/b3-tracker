using B3Tracker.Domain.Assets;
using B3Tracker.Domain.Common;

namespace B3Tracker.Domain.Tests.Assets;

public sealed class AssetTests
{
    [Fact]
    public void Create_keeps_the_ticker_and_type_and_starts_without_trades()
    {
        var asset = Asset.Create(Ticker.Create("MXRF11"), AssetType.Fii);

        Assert.Equal(Ticker.Create("MXRF11"), asset.Ticker);
        Assert.Equal(AssetType.Fii, asset.Type);
        Assert.Empty(asset.Trades);
    }

    [Fact]
    public void Create_rejects_an_unknown_asset_type()
    {
        var error = Assert.Throws<DomainValidationException>(
            () => Asset.Create(Ticker.Create("PETR4"), (AssetType)99));

        Assert.Equal("type", error.Field);
    }
}
