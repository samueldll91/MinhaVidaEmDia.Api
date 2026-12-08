namespace MinhaVidaEmDia.Api.Models;

public class Etapa
{
    public int Id { get; set; }
    public int PlanejamentoId { get; set; }
    public Planejamento Planejamento { get; set; } = null!;

    public string Titulo { get; set; } = string.Empty;
    public int Ordem { get; set; }

    public List<Tarefa> Tarefas { get; set; } = new();
}
