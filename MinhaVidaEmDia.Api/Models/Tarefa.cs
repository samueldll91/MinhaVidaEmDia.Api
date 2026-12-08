using Microsoft.EntityFrameworkCore;

namespace MinhaVidaEmDia.Api.Models;

[Index(nameof(EtapaId), nameof(Status), nameof(DataVencimento))]
public class Tarefa
{
    public int Id { get; set; }
    public int EtapaId { get; set; }
    public Etapa Etapa { get; set; } = null!;

    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public PrioridadeTarefa Prioridade { get; set; }
    public DateOnly DataVencimento { get; set; }
    public StatusTarefa Status { get; set; } = StatusTarefa.Pendente;
    public DateTime? ConcluidaEm { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
}
