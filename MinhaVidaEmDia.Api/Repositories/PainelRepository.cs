using Microsoft.EntityFrameworkCore;
using MinhaVidaEmDia.Api.Data;
using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Repositories;

public class PainelRepository : IPainelRepository
{
    private readonly AppDbContext _db;

    public PainelRepository(AppDbContext db) => _db = db;

    // Planos do usuário já com a contagem de tarefas, em uma consulta só
    public async Task<List<PlanoComContagem>> ListarPlanosAsync(int usuarioId, StatusPlanejamento status, int limite)
    {
        var query = _db.Planejamentos
            .AsNoTracking()
            .Where(p => p.UsuarioId == usuarioId && p.Status == status);

        // Em andamento: o que tem a data mais próxima primeiro. Concluídos: o mais recente primeiro.
        query = status == StatusPlanejamento.Concluido
            ? query.OrderByDescending(p => p.ConcluidoEm)
            : query.OrderBy(p => p.DataAlvo);

        return await query
            .Take(limite)
            .Select(p => new PlanoComContagem(
                p.Id,
                p.Situacao.Slug,
                p.Titulo,
                p.Status,
                p.DataInicio,
                p.DataAlvo,
                p.ConcluidoEm,
                _db.Tarefas.Count(t => t.Etapa.PlanejamentoId == p.Id),
                _db.Tarefas.Count(t => t.Etapa.PlanejamentoId == p.Id && t.Status == StatusTarefa.Concluida),
                p.Situacao.Recorrente,
                p.Competencia))
            .ToListAsync();
    }
}
