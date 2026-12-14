using System.Globalization;
using B3Tracker.Domain.Common;
using B3Tracker.Domain.Trades;

namespace B3Tracker.Domain.Assets;

public sealed class Asset
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");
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

    public Trade RegisterTrade(
        TradeType type, DateOnly date, Quantity quantity, Money unitPrice, Money fees, DateOnly today)
    {
        if (!Enum.IsDefined(type))
        {
            throw new DomainValidationException(
                "type", $"Tipo de operação desconhecido. Use {string.Join(", ", Enum.GetNames<TradeType>())}.");
        }

        if (date > today)
        {
            throw new DomainValidationException("date", "A data da operação não pode estar no futuro.");
        }

        if (unitPrice.Amount == 0)
        {
            throw new DomainValidationException("unitPrice", "O preço unitário deve ser maior que zero.");
        }

        var trade = new Trade(type, date, quantity, unitPrice, fees);
        EnsureQuantityNeverNegative([.. _trades, trade]);
        _trades.Add(trade);
        return trade;
    }

    public void RemoveTrade(int tradeId)
    {
        var trade = _trades.Single(t => t.Id == tradeId);
        EnsureQuantityNeverNegative(_trades.Where(t => t != trade));
        _trades.Remove(trade);
    }

    // shortcut: duas requisições simultâneas podem passar juntas pela regra; aceitável com um usuário só (V1), usar token de concorrência no Asset quando houver login.
    private void EnsureQuantityNeverNegative(IEnumerable<Trade> trades)
    {
        var quantity = 0m;
        foreach (var trade in TradeTimeline.Order(trades))
        {
            quantity += trade.SignedQuantity;
            if (quantity < 0)
            {
                throw new BusinessRuleException(string.Create(
                    PtBr,
                    $"A venda de {trade.Quantity.Value:0.######} em {trade.Date:dd/MM/yyyy} deixaria a quantidade de {Ticker} negativa."));
            }
        }
    }
}
