using Microsoft.EntityFrameworkCore;
using MinhaVidaEmDia.Api.Data;
using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Repositories;

public class CatalogoRepository : ICatalogoRepository
{
    private readonly AppDbContext _db;

    public CatalogoRepository(AppDbContext db) => _db = db;

    // AsNoTracking: o catálogo só é lido aqui, então o EF não precisa acompanhar as alterações
    public Task<List<Categoria>> ListarCategoriasComSituacoesAsync() =>
        _db.Categorias
            .AsNoTracking()
            .Include(c => c.Situacoes.Where(s => s.Ativa))
            .OrderBy(c => c.Ordem)
            .ToListAsync();

    public Task<Situacao?> ObterSituacaoAtivaAsync(string slug) =>
        _db.Situacoes
            .AsNoTracking()
            .Include(s => s.Categoria)
            .Include(s => s.ModelosEtapa)
            .FirstOrDefaultAsync(s => s.Slug == slug && s.Ativa);

    public Task<List<Pergunta>> ListarPerguntasAsync(string slug) =>
        _db.Perguntas
            .AsNoTracking()
            .Where(p => p.Situacao.Slug == slug && p.Situacao.Ativa)
            .Include(p => p.Opcoes)
            .OrderBy(p => p.Ordem)
            .ToListAsync();
}
