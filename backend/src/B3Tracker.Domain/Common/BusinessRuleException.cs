namespace B3Tracker.Domain.Common;

/// <summary>
/// Regra de negócio violada com valores válidos, como vender acima da posição.
/// </summary>
public sealed class BusinessRuleException(string message) : Exception(message);
