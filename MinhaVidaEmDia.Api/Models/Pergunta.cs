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

    // Limites para perguntas do tipo Numero (ex.: dia do mês de 1 a 31)
    public int? Minimo { get; set; }
    public int? Maximo { get; set; }
    public int Ordem { get; set; }

    public List<OpcaoPergunta> Opcoes { get; set; } = new();
}
