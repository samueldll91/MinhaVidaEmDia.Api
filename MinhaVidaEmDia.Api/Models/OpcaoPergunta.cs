namespace MinhaVidaEmDia.Api.Models;

public class OpcaoPergunta
{
    public int Id { get; set; }
    public int PerguntaId { get; set; }
    public Pergunta Pergunta { get; set; } = null!;

    public string Valor { get; set; } = string.Empty;
    public string Rotulo { get; set; } = string.Empty;
    public int Ordem { get; set; }
}
