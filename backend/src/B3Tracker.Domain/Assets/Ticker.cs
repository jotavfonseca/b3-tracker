using System.Text.RegularExpressions;
using B3Tracker.Domain.Common;

namespace B3Tracker.Domain.Assets;

public sealed partial record Ticker
{
    private Ticker(string value) => Value = value;

    public string Value { get; }

    /// <summary>
    /// Normaliza (sem espaços, maiúsculas) e valida o formato da B3: 4 letras e 1 ou 2 dígitos.
    /// </summary>
    public static Ticker Create(string? input)
    {
        var value = input?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!Format().IsMatch(value))
        {
            throw new DomainValidationException(
                "ticker", "O ticker deve ter 4 letras seguidas de 1 ou 2 dígitos, como PETR4 ou MXRF11.");
        }

        return new Ticker(value);
    }

    public override string ToString() => Value;

    // [0-9] em vez de \d, que também aceitaria dígitos de outros alfabetos.
    [GeneratedRegex("^[A-Z]{4}[0-9]{1,2}$")]
    private static partial Regex Format();
}
