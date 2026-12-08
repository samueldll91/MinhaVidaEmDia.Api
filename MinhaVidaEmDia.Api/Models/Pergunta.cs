namespace MinhaVidaEmDia.Api.Models;

public class Pergunta
{
    public int Id { get; set; }
    public int SituacaoId { get; set; }
    public Situacao Situacao { get; set; } = null!;

    public string Chave { get; set; } = string.Empty;
    public string Texto { get; set; } = string.Empty;
    public string? Explicacao { get; set; }
    public TipoPergunta Tipo { get; set; }
    public bool Obrigatoria { get; set; } = true;
    public int Ordem { get; set; }

    public List<OpcaoPergunta> Opcoes { get; set; } = new();
}
