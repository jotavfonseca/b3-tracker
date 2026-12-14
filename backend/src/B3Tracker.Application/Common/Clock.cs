namespace B3Tracker.Application.Common;

internal static class Clock
{
    private static readonly TimeZoneInfo SaoPaulo = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    // A B3 opera no horário de Brasília: "hoje" é a data de São Paulo, não a do servidor.
    public static DateOnly TodayInSaoPaulo(this TimeProvider time) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(time.GetUtcNow(), SaoPaulo).DateTime);
}
