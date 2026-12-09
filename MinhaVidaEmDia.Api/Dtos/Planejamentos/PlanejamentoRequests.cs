using System.ComponentModel.DataAnnotations;

namespace MinhaVidaEmDia.Api.Dtos.Planejamentos;

public class RespostaRequest
{
    [Required(ErrorMessage = "Informe a pergunta.")]
    [StringLength(100)]
    public string Chave { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a resposta.")]
    [StringLength(500)]
    public string Valor { get; set; } = string.Empty;
}

public class CriarPlanejamentoRequest
{
    [Required(ErrorMessage = "Informe a situação.")]
    [StringLength(100)]
    public string SituacaoSlug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Envie as respostas.")]
    public List<RespostaRequest> Respostas { get; set; } = new();
}

public class AtualizarRespostasRequest
{
    [Required(ErrorMessage = "Envie as respostas.")]
    public List<RespostaRequest> Respostas { get; set; } = new();
}
