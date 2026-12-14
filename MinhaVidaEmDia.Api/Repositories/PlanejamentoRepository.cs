using Microsoft.EntityFrameworkCore;
using MinhaVidaEmDia.Api.Data;
using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Repositories;

public class PlanejamentoRepository : IPlanejamentoRepository
{
    private readonly AppDbContext _db;

    public PlanejamentoRepository(AppDbContext db) => _db = db;

    // Situação com tudo o que o gerador precisa (só leitura). AsSplitQuery evita uma consulta gigante.
    private IQueryable<Situacao> SituacoesParaPlano() =>
        _db.Situacoes
            .AsNoTracking()
            .Include(s => s.Perguntas).ThenInclude(p => p.Opcoes)
            .Include(s => s.ModelosEtapa).ThenInclude(e => e.ModelosTarefa)
            .AsSplitQuery();

    public Task<Situacao?> ObterSituacaoAtivaPorSlugAsync(string slug) =>
        SituacoesParaPlano().FirstOrDefaultAsync(s => s.Slug == slug && s.Ativa);

    public Task<Situacao?> ObterSituacaoPorIdAsync(int id) =>
        SituacoesParaPlano().FirstOrDefaultAsync(s => s.Id == id);

    // O filtro por UsuarioId é o que isola os dados: plano de outra pessoa simplesmente não é encontrado
    public Task<Planejamento?> ObterDoUsuarioAsync(int usuarioId, int id) =>
        _db.Planejamentos
            .Include(p => p.Situacao)
            .Include(p => p.Etapas).ThenInclude(e => e.Tarefas)
            .Include(p => p.Respostas).ThenInclude(r => r.Pergunta)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id && p.UsuarioId == usuarioId);

    // Etapas, tarefas e respostas do rascunho saem junto, pela exclusão em cascata do banco
    public Task RemoverRascunhosAsync(int usuarioId, int situacaoId) =>
        _db.Planejamentos
            .Where(p => p.UsuarioId == usuarioId
                     && p.SituacaoId == situacaoId
                     && p.Status == StatusPlanejamento.Rascunho)
            .ExecuteDeleteAsync();

    // Já existe um plano deste mês (ativo ou concluído)? Rascunhos não contam: são descartados ao criar outro.
    public Task<bool> ExistePlanoNaoRascunhoAsync(int usuarioId, int situacaoId, DateOnly competencia) =>
        _db.Planejamentos.AnyAsync(p => p.UsuarioId == usuarioId
                                     && p.SituacaoId == situacaoId
                                     && p.Competencia == competencia
                                     && p.Status != StatusPlanejamento.Rascunho);

    public async Task AdicionarAsync(Planejamento planejamento)
    {
        _db.Planejamentos.Add(planejamento);
        await _db.SaveChangesAsync();
    }

    public async Task SubstituirConteudoAsync(Planejamento planejamento, DateOnly dataAlvo, int versaoModelo,
        List<Etapa> etapas, List<RespostaUsuario> respostas)
    {
        // Em uma transação: ou troca tudo, ou não troca nada
        await using var transacao = await _db.Database.BeginTransactionAsync();

        _db.Etapas.RemoveRange(planejamento.Etapas.ToList());          // as tarefas saem em cascata
        _db.RespostasUsuario.RemoveRange(planejamento.Respostas.ToList());
        await _db.SaveChangesAsync();

        foreach (var etapa in etapas) planejamento.Etapas.Add(etapa);
        foreach (var resposta in respostas) planejamento.Respostas.Add(resposta);

        planejamento.DataAlvo = dataAlvo;
        planejamento.VersaoModelo = versaoModelo;
        planejamento.AtualizadoEm = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await transacao.CommitAsync();
    }

    public Task SalvarAsync() => _db.SaveChangesAsync();

    public async Task RemoverAsync(Planejamento planejamento)
    {
        _db.Planejamentos.Remove(planejamento);
        await _db.SaveChangesAsync();
    }
}
