using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Repositories;

public record PlanoComContagem(
    int Id,
    string SituacaoSlug,
    string Titulo,
    StatusPlanejamento Status,
    DateOnly DataInicio,
    DateOnly DataAlvo,
    DateTime? ConcluidoEm,
    int TotalTarefas,
    int TarefasConcluidas,
    bool Recorrente,
    DateOnly? Competencia);

public interface IPainelRepository
{
    Task<List<PlanoComContagem>> ListarPlanosAsync(int usuarioId, StatusPlanejamento status, int limite);
}
