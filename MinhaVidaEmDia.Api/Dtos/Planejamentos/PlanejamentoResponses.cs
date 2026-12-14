namespace MinhaVidaEmDia.Api.Dtos.Planejamentos;

public record TarefaResponse(
    int Id, string Titulo, string? Descricao, string Prioridade, DateOnly DataVencimento, string Status);

public record EtapaResponse(int Id, string Titulo, int Ordem, List<TarefaResponse> Tarefas);

public record RespostaPlanejamentoResponse(string Chave, string Valor);

// TarefasAntecipadas só vem preenchido ao criar ou ajustar o rascunho (é o aviso de "prazo apertado")
public record PlanejamentoResponse(
    int Id,
    string SituacaoSlug,
    string Titulo,
    string? Descricao,
    string Status,
    DateOnly DataInicio,
    DateOnly DataAlvo,
    bool Recorrente,
    DateOnly? Competencia,
    int TotalTarefas,
    int TarefasConcluidas,
    int ProgressoPercentual,
    int? TarefasAntecipadas,
    List<RespostaPlanejamentoResponse> Respostas,
    List<EtapaResponse> Etapas);
