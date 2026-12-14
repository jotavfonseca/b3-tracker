namespace B3Tracker.Domain.Common;

/// <summary>
/// Limite dos valores decimais do domínio: até 6 casas e 12 dígitos inteiros.
/// Acima disso o valor seria arredondado ou recusado ao gravar, e não voltaria igual.
/// </summary>
internal static class DecimalLimits
{
    private const decimal Max = 1_000_000_000_000m;

    public static void Ensure(decimal value, string field)
    {
        if (decimal.Round(value, 6) != value)
        {
            throw new DomainValidationException(field, "O valor aceita no máximo 6 casas decimais.");
        }

        if (Math.Abs(value) >= Max)
        {
            throw new DomainValidationException(field, "O valor é grande demais.");
        }
    }
}
