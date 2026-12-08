using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Repositories;

public interface ICatalogoRepository
{
    Task<List<Categoria>> ListarCategoriasComSituacoesAsync();
    Task<Situacao?> ObterSituacaoAtivaAsync(string slug);
    Task<List<Pergunta>> ListarPerguntasAsync(string slug);
}
