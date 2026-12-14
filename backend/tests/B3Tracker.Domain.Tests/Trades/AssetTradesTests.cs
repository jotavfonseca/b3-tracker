using B3Tracker.Domain.Assets;
using B3Tracker.Domain.Common;
using B3Tracker.Domain.Trades;

namespace B3Tracker.Domain.Tests.Trades;

public sealed class AssetTradesTests
{
    private static readonly DateOnly Today = new(2026, 3, 31);
    private readonly Asset _asset = Asset.Create(Ticker.Create("PETR4"), AssetType.Stock);

    [Fact]
    public void Registers_a_simple_buy()
    {
        var trade = Buy(100, new DateOnly(2026, 3, 10));

        Assert.Equal(TradeType.Buy, trade.Type);
        Assert.Equal(100, trade.Quantity.Value);
        Assert.Single(_asset.Trades);
    }

    [Fact]
    public void Accepts_a_partial_sell_and_a_sell_that_zeroes_the_position()
    {
        Buy(100, new DateOnly(2026, 3, 10));

        Sell(40, new DateOnly(2026, 3, 11));
        Sell(60, new DateOnly(2026, 3, 12));

        Assert.Equal(3, _asset.Trades.Count);
        Assert.Throws<BusinessRuleException>(() => Sell(1, new DateOnly(2026, 3, 13)));
    }

    [Fact]
    public void The_rejection_message_names_the_new_trade_not_an_existing_one_on_the_same_day()
    {
        WithId(Buy(100, new DateOnly(2026, 3, 10)), 1);
        WithId(Sell(60, new DateOnly(2026, 3, 11)), 2);

        var error = Assert.Throws<BusinessRuleException>(() => Sell(50, new DateOnly(2026, 3, 11)));

        Assert.StartsWith("A venda de 50 em 11/03/2026", error.Message);
    }

    [Theory]
    [InlineData(0.0000001)]
    [InlineData(1_000_000_000_000)]
    public void Rejects_values_the_database_cannot_store_exactly(decimal quantity)
    {
        var error = Assert.Throws<DomainValidationException>(() => Quantity.Create(quantity));

        Assert.Equal("quantity", error.Field);
    }

    [Fact]
    public void Rejects_a_sell_above_the_position_without_registering_it()
    {
        Buy(100, new DateOnly(2026, 3, 10));

        var error = Assert.Throws<BusinessRuleException>(() => Sell(101, new DateOnly(2026, 3, 11)));

        Assert.Equal("A venda de 101 em 11/03/2026 deixaria a quantidade de PETR4 negativa.", error.Message);
        Assert.Single(_asset.Trades);
    }

    [Fact]
    public void Rejects_a_sell_dated_before_the_buy_that_would_cover_it()
    {
        Buy(100, new DateOnly(2026, 3, 10));

        Assert.Throws<BusinessRuleException>(() => Sell(50, new DateOnly(2026, 3, 5)));
    }

    [Fact]
    public void Accepts_buy_and_sell_on_the_same_day()
    {
        var day = new DateOnly(2026, 3, 10);
        Buy(50, day);
        Sell(50, day);

        Assert.Equal(2, _asset.Trades.Count);
    }

    [Fact]
    public void Same_day_buy_covers_a_sell_registered_before_it()
    {
        var day = new DateOnly(2026, 3, 10);
        WithId(Buy(100, day.AddDays(-1)), 1);
        WithId(Sell(100, day), 2);

        // A compra entra depois da venda no registro, mas no mesmo dia vem antes dela na linha do tempo.
        Buy(30, day);
        Sell(30, day);

        Assert.Equal(4, _asset.Trades.Count);
    }

    [Fact]
    public void Rejects_removing_a_buy_that_covers_a_later_sell()
    {
        var buy = WithId(Buy(100, new DateOnly(2026, 3, 10)), 1);
        WithId(Sell(60, new DateOnly(2026, 3, 11)), 2);

        Assert.Throws<BusinessRuleException>(() => _asset.RemoveTrade(buy.Id));
        Assert.Equal(2, _asset.Trades.Count);
    }

    [Fact]
    public void Removes_a_sell()
    {
        WithId(Buy(100, new DateOnly(2026, 3, 10)), 1);
        var sell = WithId(Sell(60, new DateOnly(2026, 3, 11)), 2);

        _asset.RemoveTrade(sell.Id);

        Assert.Single(_asset.Trades);
    }

    [Theory]
    [InlineData(0, 10, 0, "quantity")]
    [InlineData(-1, 10, 0, "quantity")]
    [InlineData(1, 0, 0, "unitPrice")]
    [InlineData(1, -1, 0, "unitPrice")]
    [InlineData(1, 10, -0.01, "fees")]
    public void Rejects_invalid_values_naming_the_field(decimal quantity, decimal unitPrice, decimal fees, string field)
    {
        var error = Assert.Throws<DomainValidationException>(() => _asset.RegisterTrade(
            TradeType.Buy,
            Today,
            Quantity.Create(quantity),
            Money.Create(unitPrice, "unitPrice"),
            Money.Create(fees, "fees"),
            Today));

        Assert.Equal(field, error.Field);
    }

    [Fact]
    public void Rejects_a_future_date()
    {
        var error = Assert.Throws<DomainValidationException>(() => Buy(1, Today.AddDays(1)));

        Assert.Equal("date", error.Field);
    }

    [Fact]
    public void Rejects_an_unknown_trade_type()
    {
        var error = Assert.Throws<DomainValidationException>(() => _asset.RegisterTrade(
            (TradeType)99, Today, Quantity.Create(1), Money.Create(10, "unitPrice"), Money.Create(0, "fees"), Today));

        Assert.Equal("type", error.Field);
    }

    private Trade Buy(decimal quantity, DateOnly date) => Register(TradeType.Buy, quantity, date);

    private Trade Sell(decimal quantity, DateOnly date) => Register(TradeType.Sell, quantity, date);

    private Trade Register(TradeType type, decimal quantity, DateOnly date) => _asset.RegisterTrade(
        type, date, Quantity.Create(quantity), Money.Create(10, "unitPrice"), Money.Create(0, "fees"), Today);

    // Sem banco, o id fica 0. Reflection simula o id que o EF daria ao gravar, sem abrir um setter no domínio.
    private static Trade WithId(Trade trade, int id)
    {
        typeof(Trade).GetProperty(nameof(Trade.Id))!.SetValue(trade, id);
        return trade;
    }
}
