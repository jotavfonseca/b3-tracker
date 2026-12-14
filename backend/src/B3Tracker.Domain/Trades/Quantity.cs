using B3Tracker.Domain.Common;

namespace B3Tracker.Domain.Trades;

public sealed record Quantity
{
    private Quantity(decimal value) => Value = value;

    public decimal Value { get; }

    public static Quantity Create(decimal value)
    {
        if (value <= 0)
        {
            throw new DomainValidationException("quantity", "A quantidade deve ser maior que zero.");
        }

        DecimalLimits.Ensure(value, "quantity");
        return new Quantity(value);
    }
}
