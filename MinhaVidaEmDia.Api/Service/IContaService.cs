namespace MinhaVidaEmDia.Api.Services;

public interface IContaService
{
    Task ExcluirAsync(int usuarioId, string senha);
}
