using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Repositories;

public enum FiltroTarefa
{
    Pendentes,
    Atrasadas,
    Hoje,
    Semana,
    Proximas,
    Concluidas
}

public interface ITarefaRepository
{
    Task<List<Tarefa>> ListarAsync(int usuarioId, DateOnly hoje, FiltroTarefa filtro, int? planejamentoId, int limite);
    Task<int> ContarPorFiltroAsync(int usuarioId, DateOnly hoje, FiltroTarefa filtro);
    Task<Tarefa?> ObterDoUsuarioAsync(int usuarioId, int tarefaId);
    Task<(int Total, int ConcluidasExceto)> ContarAsync(int planejamentoId, int exetoTarefaId);
    Task SalvarAsync();
}
