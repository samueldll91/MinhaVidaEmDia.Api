using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MinhaVidaEmDia.Api.Models;

[Index(nameof(Email), IsUnique = true)]
public class Usuario
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(255)]
    public string SenhaHash { get; set; } = string.Empty;

    // Data em que a pessoa aceitou a política de privacidade (LGPD)
    public DateTime AceiteTermosEm { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;

    public List<Planejamento> Planejamentos { get; set; } = new();
    public List<RefreshToken> RefreshTokens { get; set; } = new();
}
