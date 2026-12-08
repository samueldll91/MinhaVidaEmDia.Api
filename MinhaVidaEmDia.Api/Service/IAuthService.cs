using MinhaVidaEmDia.Api.Dtos.Auth;

namespace MinhaVidaEmDia.Api.Services;

public interface IAuthService
{
    Task<AuthResultado> CadastrarAsync(CadastroRequest request);
    Task<AuthResultado> LoginAsync(LoginRequest request);
    Task<AuthResultado> RenovarAsync(string? refreshToken);
    Task LogoutAsync(string? refreshToken);
    Task<UsuarioResponse> ObterUsuarioAsync(int usuarioId);
}
