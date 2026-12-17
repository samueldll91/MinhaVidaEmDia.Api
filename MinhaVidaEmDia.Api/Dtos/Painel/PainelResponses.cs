using MinhaVidaEmDia.Api.Dtos.Catalogo;
using MinhaVidaEmDia.Api.Dtos.Tarefas;

namespace MinhaVidaEmDia.Api.Dtos.Painel;

// DiasParaDataAlvo: negativo = data já passou. Vem vazio no histórico.
public record PlanoResumoResponse(
    int Id,
    string SituacaoSlug,
    string Titulo,
    string Status,
    DateOnly DataInicio,
    DateOnly DataAlvo,
    DateTime? ConcluidoEm,
    int TotalTarefas,
    int TarefasConcluidas,
    int ProgressoPercentual,
    int? DiasParaDataAlvo,
    bool Recorrente,
    DateOnly? Competencia);

public record DashboardResponse(
    string Nome,
    DateOnly Hoje,
    List<PlanoResumoResponse> EmAndamento,
    List<PlanoResumoResponse> EmPreparacao,
    int TotalAtrasadas,
    List<TarefaListaResponse> Atrasadas,
    int TotalParaHoje,
    List<TarefaListaResponse> Proximas,
    List<SituacaoResumoResponse> Recomendadas);
