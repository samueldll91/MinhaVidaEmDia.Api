namespace MinhaVidaEmDia.Api.Models;

public class ModeloEtapa
{
    public int Id { get; set; }
    public int SituacaoId { get; set; }
    public Situacao Situacao { get; set; } = null!;

    public string Titulo { get; set; } = string.Empty;
    public int Ordem { get; set; }

    public List<ModeloTarefa> ModelosTarefa { get; set; } = new();
}
