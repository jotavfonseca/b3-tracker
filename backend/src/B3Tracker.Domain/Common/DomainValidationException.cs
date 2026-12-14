namespace B3Tracker.Domain.Common;

/// <summary>
/// Valor inválido para um conceito do domínio. Field nomeia o campo, para a Api montar o erro de validação.
/// </summary>
public sealed class DomainValidationException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;
}
