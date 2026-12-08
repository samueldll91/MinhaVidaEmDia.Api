using Microsoft.EntityFrameworkCore;

namespace MinhaVidaEmDia.Api.Models;

[Index(nameof(PlanejamentoId), nameof(PerguntaId), IsUnique = true)]
public class RespostaUsuario
{
    public int Id { get; set; }
    public int PlanejamentoId { get; set; }
    public Planejamento Planejamento { get; set; } = null!;
    public int PerguntaId { get; set; }
    public Pergunta Pergunta { get; set; } = null!;

    public string Valor { get; set; } = string.Empty;
}
