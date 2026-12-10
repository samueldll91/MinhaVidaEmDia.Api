using Microsoft.EntityFrameworkCore;
using MinhaVidaEmDia.Api.Data;

namespace MinhaVidaEmDia.Api.Repositories;

public class ContaRepository : IContaRepository
{
    private readonly AppDbContext _db;

    public ContaRepository(AppDbContext db) => _db = db;

    // Apaga a conta e tudo o que pertence a ela. Os planos, etapas, tarefas, respostas e
    // refresh tokens saem pela exclusão em cascata do banco.
    public async Task ExcluirUsuarioAsync(int usuarioId)
    {
        await using var transacao = await _db.Database.BeginTransactionAsync();

        // Planos que apontam para outros planos (recorrência) travariam a exclusão no MySQL.
        // Soltamos esse vínculo antes.
        await _db.Planejamentos
            .Where(p => p.UsuarioId == usuarioId)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.PlanejamentoOrigemId, (int?)null));

        await _db.Usuarios
            .Where(u => u.Id == usuarioId)
            .ExecuteDeleteAsync();

        await transacao.CommitAsync();
    }
}
