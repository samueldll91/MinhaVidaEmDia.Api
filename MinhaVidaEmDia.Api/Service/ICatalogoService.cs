using MinhaVidaEmDia.Api.Dtos.Catalogo;

namespace MinhaVidaEmDia.Api.Services;

public interface ICatalogoService
{
    Task<List<CategoriaResponse>> ListarCategoriasAsync();
    Task<SituacaoDetalheResponse> ObterSituacaoAsync(string slug);
    Task<List<PerguntaResponse>> ListarPerguntasAsync(string slug);
}
