using Microsoft.AspNetCore.Identity;
using MinhaVidaEmDia.Api.Middleware;
using MinhaVidaEmDia.Api.Models;
using MinhaVidaEmDia.Api.Repositories;

namespace MinhaVidaEmDia.Api.Services;

public class ContaService : IContaService
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IContaRepository _contas;
    private readonly IPasswordHasher<Usuario> _hasher;

    public ContaService(IUsuarioRepository usuarios, IContaRepository contas, IPasswordHasher<Usuario> hasher)
    {
        _usuarios = usuarios;
        _contas = contas;
        _hasher = hasher;
    }

    public async Task ExcluirAsync(int usuarioId, string senha)
    {
        var usuario = await _usuarios.ObterPorIdAsync(usuarioId)
            ?? throw new NaoEncontradoException("Usuário não encontrado.");

        // Ação sem volta: pedimos a senha de novo. Erro 400 (e não 401) para a tela não tratar como sessão expirada.
        if (_hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, senha) == PasswordVerificationResult.Failed)
            throw new ValidacaoException("Senha incorreta.");

        await _contas.ExcluirUsuarioAsync(usuarioId);
    }
}
