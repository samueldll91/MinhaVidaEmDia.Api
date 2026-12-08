using System.ComponentModel.DataAnnotations;

namespace MinhaVidaEmDia.Api.Dtos.Auth;

public class LoginRequest
{
    [Required(ErrorMessage = "Informe seu e-mail.")]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe sua senha.")]
    [StringLength(100)]
    public string Senha { get; set; } = string.Empty;
}
