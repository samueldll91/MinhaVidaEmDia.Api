namespace MinhaVidaEmDia.Api.Services;

public static class Relogio
{
    // "Hoje" no horário de Brasília (UTC-3, sem horário de verão desde 2019)
    public static DateOnly Hoje() => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-3));
}
