using MinhaVidaEmDia.Api.Dtos.Planejamentos;

namespace MinhaVidaEmDia.Api.Services;

public interface IPlanejamentoService
{
    Task<PlanejamentoResponse> CriarRascunhoAsync(int usuarioId, CriarPlanejamentoRequest request);
    Task<PlanejamentoResponse> ObterAsync(int usuarioId, int id);
    Task<PlanejamentoResponse> AtualizarRespostasAsync(int usuarioId, int id, AtualizarRespostasRequest request);
    Task<PlanejamentoResponse> AtivarAsync(int usuarioId, int id);
    Task<PlanejamentoResponse> CriarProximoMesAsync(int usuarioId, int id);
    Task ExcluirRascunhoAsync(int usuarioId, int id);
}
