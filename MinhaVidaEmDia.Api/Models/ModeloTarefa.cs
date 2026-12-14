namespace MinhaVidaEmDia.Api.Models;

public class ModeloTarefa
{
    public int Id { get; set; }
    public int ModeloEtapaId { get; set; }
    public ModeloEtapa ModeloEtapa { get; set; } = null!;

    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public PrioridadeTarefa Prioridade { get; set; }
    public int OffsetDias { get; set; }

    public int? PerguntaCondicaoId { get; set; }
    public Pergunta? PerguntaCondicao { get; set; }
    public string? ValorCondicao { get; set; }

    // Quando preenchida, a data da tarefa é calculada pelo DIA DO MÊS que a pessoa respondeu nessa pergunta
    public int? PerguntaDiaId { get; set; }
    public Pergunta? PerguntaDia { get; set; }
}
