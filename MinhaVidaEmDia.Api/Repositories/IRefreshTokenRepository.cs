using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> ObterPorHashAsync(string hash);
    Task AdicionarAsync(RefreshToken token);
    Task SalvarAsync();
    Task RevogarTodosDoUsuarioAsync(int usuarioId);
}
