using B3Tracker.Domain.Assets;
using B3Tracker.Domain.Common;

namespace B3Tracker.Domain.Tests.Assets;

public sealed class TickerTests
{
    [Theory]
    [InlineData("PETR4", "PETR4")]
    [InlineData(" petr4 ", "PETR4")]
    [InlineData("mxrf11", "MXRF11")]
    [InlineData("BOVA11", "BOVA11")]
    [InlineData("AAPL34", "AAPL34")]
    public void Create_normalizes_valid_tickers(string input, string expected)
    {
        Assert.Equal(expected, Ticker.Create(input).Value);
    }

    [Theory]
    [InlineData("PETR")]
    [InlineData("PETR4F")]
    [InlineData("12345")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("PETR123")]
    [InlineData("PET4")]
    public void Create_rejects_invalid_tickers_naming_the_ticker_field(string? input)
    {
        var error = Assert.Throws<DomainValidationException>(() => Ticker.Create(input));

        Assert.Equal("ticker", error.Field);
    }

    [Fact]
    public void Tickers_with_the_same_value_are_equal()
    {
        Assert.Equal(Ticker.Create("petr4"), Ticker.Create("PETR4"));
    }
}
