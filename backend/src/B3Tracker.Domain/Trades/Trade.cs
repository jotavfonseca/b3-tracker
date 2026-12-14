namespace B3Tracker.Domain.Trades;

/// <summary>
/// Compra ou venda de um ativo. Entidade interna do agregado Asset: só ele cria e remove operações.
/// </summary>
public sealed class Trade
{
    // Usado só pelo EF Core ao materializar do banco.
    private Trade()
    {
        Quantity = null!;
        UnitPrice = null!;
        Fees = null!;
    }

    internal Trade(TradeType type, DateOnly date, Quantity quantity, Money unitPrice, Money fees)
    {
        Type = type;
        Date = date;
        Quantity = quantity;
        UnitPrice = unitPrice;
        Fees = fees;
    }

    public int Id { get; private set; }
    public TradeType Type { get; private set; }
    public DateOnly Date { get; private set; }
    public Quantity Quantity { get; private set; }
    public Money UnitPrice { get; private set; }
    public Money Fees { get; private set; }

    internal decimal SignedQuantity => Type == TradeType.Buy ? Quantity.Value : -Quantity.Value;
}
