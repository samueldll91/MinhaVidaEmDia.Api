using Microsoft.EntityFrameworkCore;
using MinhaVidaEmDia.Api.Data;
using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _db;

    public RefreshTokenRepository(AppDbContext db) => _db = db;

    public Task<RefreshToken?> ObterPorHashAsync(string hash) =>
        _db.RefreshTokens.Include(t => t.Usuario).FirstOrDefaultAsync(t => t.TokenHash == hash);

    public async Task AdicionarAsync(RefreshToken token)
    {
        _db.RefreshTokens.Add(token);
        await _db.SaveChangesAsync();
    }

    // Persiste alterações feitas em um token que já foi carregado (ex.: marcar como revogado)
    public Task SalvarAsync() => _db.SaveChangesAsync();

    public async Task RevogarTodosDoUsuarioAsync(int usuarioId)
    {
        DateTime? agora = DateTime.UtcNow;

        await _db.RefreshTokens
            .Where(t => t.UsuarioId == usuarioId && t.RevogadoEm == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevogadoEm, agora));
    }
}
