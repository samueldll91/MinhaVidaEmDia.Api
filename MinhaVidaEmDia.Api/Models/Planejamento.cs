using Microsoft.EntityFrameworkCore;

namespace MinhaVidaEmDia.Api.Models;

[Index(nameof(UsuarioId), nameof(Status))]
[Index(nameof(UsuarioId), nameof(SituacaoId), nameof(Competencia), IsUnique = true)]
public class Planejamento
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public int SituacaoId { get; set; }
    public Situacao Situacao { get; set; } = null!;

    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public DateOnly DataInicio { get; set; }
    public DateOnly DataAlvo { get; set; }
    public StatusPlanejamento Status { get; set; } = StatusPlanejamento.Rascunho;

    public DateOnly? Competencia { get; set; }
    public int? PlanejamentoOrigemId { get; set; }
    public Planejamento? PlanejamentoOrigem { get; set; }

    public int VersaoModelo { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? ConcluidoEm { get; set; }

    public List<Etapa> Etapas { get; set; } = new();
    public List<RespostaUsuario> Respostas { get; set; } = new();
}
