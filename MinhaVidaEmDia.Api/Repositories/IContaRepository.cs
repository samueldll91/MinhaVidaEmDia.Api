namespace MinhaVidaEmDia.Api.Repositories;

public interface IContaRepository
{
    Task ExcluirUsuarioAsync(int usuarioId);
}
