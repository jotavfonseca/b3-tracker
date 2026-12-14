using B3Tracker.Domain.Common;

namespace B3Tracker.Domain.Trades;

/// <summary>
/// Valor em reais, nunca negativo. Field nomeia o campo de origem no erro de validação.
/// </summary>
public sealed record Money
{
    private Money(decimal amount) => Amount = amount;

    public decimal Amount { get; }

    public static Money Create(decimal amount, string field)
    {
        if (amount < 0)
        {
            throw new DomainValidationException(field, "O valor não pode ser negativo.");
        }

        DecimalLimits.Ensure(amount, field);
        return new Money(amount);
    }
}
