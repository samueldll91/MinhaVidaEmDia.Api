using Microsoft.EntityFrameworkCore;
using MinhaVidaEmDia.Api.Data;
using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Repositories;

public class TarefaRepository : ITarefaRepository
{
    private readonly AppDbContext _db;

    public TarefaRepository(AppDbContext db) => _db = db;

    public async Task<List<Tarefa>> ListarAsync(
        int usuarioId, DateOnly hoje, FiltroTarefa filtro, int? planejamentoId, int limite) =>
        await Filtrar(usuarioId, hoje, filtro, planejamentoId)
            .Include(t => t.Etapa).ThenInclude(e => e.Planejamento)
            .Take(limite)
            .ToListAsync();

    public Task<int> ContarPorFiltroAsync(int usuarioId, DateOnly hoje, FiltroTarefa filtro) =>
        Filtrar(usuarioId, hoje, filtro, null).CountAsync();

    // O filtro por UsuarioId isola os dados: tarefa de outra pessoa não é encontrada
    public Task<Tarefa?> ObterDoUsuarioAsync(int usuarioId, int tarefaId) =>
        _db.Tarefas
            .Include(t => t.Etapa).ThenInclude(e => e.Planejamento)
            .FirstOrDefaultAsync(t => t.Id == tarefaId && t.Etapa.Planejamento.UsuarioId == usuarioId);

    // Total de tarefas do plano e quantas já estão concluídas, sem contar a tarefa que está sendo alterada
    public async Task<(int Total, int ConcluidasExceto)> ContarAsync(int planejamentoId, int exetoTarefaId)
    {
        var doPlano = _db.Tarefas.Where(t => t.Etapa.PlanejamentoId == planejamentoId);

        var total = await doPlano.CountAsync();
        var concluidas = await doPlano.CountAsync(t => t.Id != exetoTarefaId && t.Status == StatusTarefa.Concluida);

        return (total, concluidas);
    }

    public Task SalvarAsync() => _db.SaveChangesAsync();

    // Rascunhos ficam de fora: só tarefas de planos ativos ou concluídos aparecem nas listas
    private IQueryable<Tarefa> Filtrar(int usuarioId, DateOnly hoje, FiltroTarefa filtro, int? planejamentoId)
    {
        var query = _db.Tarefas
            .AsNoTracking()
            .Where(t => t.Etapa.Planejamento.UsuarioId == usuarioId
                     && t.Etapa.Planejamento.Status != StatusPlanejamento.Rascunho);

        if (planejamentoId is not null)
            query = query.Where(t => t.Etapa.PlanejamentoId == planejamentoId);

        var fimDaSemana = hoje.AddDays(6);

        IQueryable<Tarefa> resultado = filtro switch
        {
            FiltroTarefa.Atrasadas => query
                .Where(t => t.Status == StatusTarefa.Pendente && t.DataVencimento < hoje)
                .OrderBy(t => t.DataVencimento).ThenByDescending(t => t.Prioridade).ThenBy(t => t.Id),

            FiltroTarefa.Hoje => query
                .Where(t => t.Status == StatusTarefa.Pendente && t.DataVencimento == hoje)
                .OrderByDescending(t => t.Prioridade).ThenBy(t => t.Id),

            FiltroTarefa.Semana => query
                .Where(t => t.Status == StatusTarefa.Pendente && t.DataVencimento >= hoje && t.DataVencimento <= fimDaSemana)
                .OrderBy(t => t.DataVencimento).ThenByDescending(t => t.Prioridade).ThenBy(t => t.Id),

            FiltroTarefa.Proximas => query
                .Where(t => t.Status == StatusTarefa.Pendente && t.DataVencimento >= hoje)
                .OrderBy(t => t.DataVencimento).ThenByDescending(t => t.Prioridade).ThenBy(t => t.Id),

            FiltroTarefa.Concluidas => query
                .Where(t => t.Status == StatusTarefa.Concluida)
                .OrderByDescending(t => t.ConcluidaEm).ThenBy(t => t.Id),

            _ => query
                .Where(t => t.Status == StatusTarefa.Pendente)
                .OrderBy(t => t.DataVencimento).ThenByDescending(t => t.Prioridade).ThenBy(t => t.Id)
        };

        return resultado;
    }
}
