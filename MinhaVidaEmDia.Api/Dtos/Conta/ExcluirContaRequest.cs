using System.ComponentModel.DataAnnotations;

namespace MinhaVidaEmDia.Api.Dtos.Conta;

public class ExcluirContaRequest
{
    [Required(ErrorMessage = "Informe sua senha para confirmar.")]
    [StringLength(100)]
    public string Senha { get; set; } = string.Empty;
}
