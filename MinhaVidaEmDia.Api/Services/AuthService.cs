using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MinhaVidaEmDia.Api.Dtos.Auth;
using MinhaVidaEmDia.Api.Middleware;
using MinhaVidaEmDia.Api.Models;
using MinhaVidaEmDia.Api.Repositories;

namespace MinhaVidaEmDia.Api.Services;

public class AuthService : IAuthService
{
    private const string MensagemSessaoExpirada = "Sua sessão expirou. Entre novamente.";

    private readonly IUsuarioRepository _usuarios;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly ITokenService _tokens;
    private readonly IPasswordHasher<Usuario> _hasher;
    private readonly JwtSettings _jwt;

    public AuthService(
        IUsuarioRepository usuarios,
        IRefreshTokenRepository refreshTokens,
        ITokenService tokens,
        IPasswordHasher<Usuario> hasher,
        IOptions<JwtSettings> jwt)
    {
        _usuarios = usuarios;
        _refreshTokens = refreshTokens;
        _tokens = tokens;
        _hasher = hasher;
        _jwt = jwt.Value;
    }

    public async Task<AuthResultado> CadastrarAsync(CadastroRequest request)
    {
        if (!request.AceitouTermos)
            throw new ValidacaoException("É preciso aceitar a política de privacidade para criar a conta.");

        var email = Normalizar(request.Email);

        if (await _usuarios.EmailExisteAsync(email))
            throw new ConflitoException("Este e-mail já está cadastrado.");

        var usuario = new Usuario
        {
            Nome = request.Nome.Trim(),
            Email = email,
            AceiteTermosEm = DateTime.UtcNow
        };
        usuario.SenhaHash = _hasher.HashPassword(usuario, request.Senha);

        try
        {
            await _usuarios.AdicionarAsync(usuario);
        }
        catch (DbUpdateException)
        {
            // Duas pessoas cadastrando o mesmo e-mail ao mesmo tempo: o índice único do banco barra a segunda
            throw new ConflitoException("Este e-mail já está cadastrado.");
        }

        return await EmitirTokensAsync(usuario);
    }

    public async Task<AuthResultado> LoginAsync(LoginRequest request)
    {
        var usuario = await _usuarios.ObterPorEmailAsync(Normalizar(request.Email));

        // Mesma mensagem para e-mail inexistente e senha errada, para não revelar quais e-mails têm conta
        if (usuario is null ||
            _hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, request.Senha) == PasswordVerificationResult.Failed)
        {
            throw new NaoAutorizadoException("E-mail ou senha incorretos.");
        }

        return await EmitirTokensAsync(usuario);
    }

    public async Task<AuthResultado> RenovarAsync(string? refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new NaoAutorizadoException(MensagemSessaoExpirada);

        var atual = await _refreshTokens.ObterPorHashAsync(_tokens.CalcularHash(refreshToken));

        if (atual is null)
            throw new NaoAutorizadoException(MensagemSessaoExpirada);

        // Token já usado sendo apresentado de novo: pode ser cópia roubada. Encerra todas as sessões da pessoa.
        if (atual.RevogadoEm is not null)
        {
            await _refreshTokens.RevogarTodosDoUsuarioAsync(atual.UsuarioId);
            throw new NaoAutorizadoException(MensagemSessaoExpirada);
        }

        if (atual.ExpiraEm <= DateTime.UtcNow)
            throw new NaoAutorizadoException(MensagemSessaoExpirada);

        // Rotação: o token usado deixa de valer e um novo é emitido
        atual.RevogadoEm = DateTime.UtcNow;
        await _refreshTokens.SalvarAsync();

        return await EmitirTokensAsync(atual.Usuario);
    }

    public async Task LogoutAsync(string? refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken)) return;

        var atual = await _refreshTokens.ObterPorHashAsync(_tokens.CalcularHash(refreshToken));
        if (atual is null || atual.RevogadoEm is not null) return;

        atual.RevogadoEm = DateTime.UtcNow;
        await _refreshTokens.SalvarAsync();
    }

    public async Task<UsuarioResponse> ObterUsuarioAsync(int usuarioId)
    {
        var usuario = await _usuarios.ObterPorIdAsync(usuarioId)
            ?? throw new NaoEncontradoException("Usuário não encontrado.");

        return ParaResponse(usuario);
    }

    private async Task<AuthResultado> EmitirTokensAsync(Usuario usuario)
    {
        var (accessToken, accessExpira) = _tokens.GerarAccessToken(usuario);

        var refreshPuro = _tokens.GerarRefreshToken();
        var refresh = new RefreshToken
        {
            UsuarioId = usuario.Id,
            TokenHash = _tokens.CalcularHash(refreshPuro),
            ExpiraEm = DateTime.UtcNow.AddDays(_jwt.DiasRefreshToken)
        };
        await _refreshTokens.AdicionarAsync(refresh);

        var resposta = new AuthResponse(accessToken, accessExpira, ParaResponse(usuario));
        return new AuthResultado(resposta, refreshPuro, refresh.ExpiraEm);
    }

    private static string Normalizar(string email) => email.Trim().ToLowerInvariant();

    private static UsuarioResponse ParaResponse(Usuario u) => new(u.Id, u.Nome, u.Email);
}
