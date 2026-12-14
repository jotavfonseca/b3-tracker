namespace B3Tracker.Domain.Trades;

/// <summary>
/// Única definição da ordem cronológica das operações, usada pela regra de quantidade e pelo cálculo de posição.
/// </summary>
public static class TradeTimeline
{
    // No mesmo dia, compras antes das vendas: assim o day trade é aceito.
    // Empate final pela ordem de registro; a operação ainda não gravada (Id 0) é a última.
    public static IOrderedEnumerable<Trade> Order(IEnumerable<Trade> trades) => trades
        .OrderBy(t => t.Date)
        .ThenBy(t => t.Type == TradeType.Buy ? 0 : 1)
        .ThenBy(t => t.Id == 0 ? int.MaxValue : t.Id);
}
