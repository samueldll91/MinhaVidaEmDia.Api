using MinhaVidaEmDia.Api.Dtos.Tarefas;

namespace MinhaVidaEmDia.Api.Services;

public interface ITarefaService
{
    Task<List<TarefaListaResponse>> ListarAsync(int usuarioId, string? filtro, int? planejamentoId);
    Task<TarefaResultadoResponse> ConcluirAsync(int usuarioId, int id);
    Task<TarefaResultadoResponse> ReabrirAsync(int usuarioId, int id);
    Task<TarefaListaResponse> AtualizarAsync(int usuarioId, int id, AtualizarTarefaRequest request);
}
