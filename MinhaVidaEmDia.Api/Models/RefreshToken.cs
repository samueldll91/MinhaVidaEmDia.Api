using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MinhaVidaEmDia.Api.Models;

[Index(nameof(TokenHash), IsUnique = true)]
public class RefreshToken
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    // Guardamos apenas o hash (SHA-256 em hexadecimal = 64 caracteres), nunca o token puro
    [MaxLength(64)]
    public string TokenHash { get; set; } = string.Empty;

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime ExpiraEm { get; set; }
    public DateTime? RevogadoEm { get; set; }
}
