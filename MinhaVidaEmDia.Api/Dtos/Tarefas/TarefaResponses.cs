namespace MinhaVidaEmDia.Api.Dtos.Tarefas;

public record TarefaListaResponse(
    int Id,
    int PlanejamentoId,
    string PlanejamentoTitulo,
    string EtapaTitulo,
    string Titulo,
    string? Descricao,
    string Prioridade,
    DateOnly DataVencimento,
    string Status,
    DateTime? ConcluidaEm);

public record ProgressoPlanoResponse(
    int PlanejamentoId, string Status, int TotalTarefas, int TarefasConcluidas, int ProgressoPercentual);

// Devolvido ao concluir ou reabrir: a tarefa e o novo andamento do plano (a tela atualiza o anel na hora)
public record TarefaResultadoResponse(TarefaListaResponse Tarefa, ProgressoPlanoResponse Plano);
