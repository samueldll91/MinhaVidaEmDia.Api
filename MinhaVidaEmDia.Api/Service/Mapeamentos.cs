using MinhaVidaEmDia.Api.Dtos.Painel;
using MinhaVidaEmDia.Api.Dtos.Tarefas;
using MinhaVidaEmDia.Api.Models;
using MinhaVidaEmDia.Api.Repositories;

namespace MinhaVidaEmDia.Api.Services;

internal static class Mapeamentos
{
    // O MySQL devolve datas sem indicar o fuso. Marcamos como UTC para o JSON sair com "Z" no fim.
    public static DateTime? Utc(DateTime? valor) =>
        valor is null ? null : DateTime.SpecifyKind(valor.Value, DateTimeKind.Utc);

    public static int Percentual(int total, int concluidas) =>
        total == 0 ? 0 : (int)Math.Round(100.0 * concluidas / total);

    public static TarefaListaResponse ParaLista(Tarefa t) => new(
        t.Id,
        t.Etapa.PlanejamentoId,
        t.Etapa.Planejamento.Titulo,
        t.Etapa.Titulo,
        t.Titulo,
        t.Descricao,
        t.Prioridade.ToString(),
        t.DataVencimento,
        t.Status.ToString(),
        Utc(t.ConcluidaEm));

    public static PlanoResumoResponse ParaResumo(PlanoComContagem p, DateOnly? hoje) => new(
        p.Id,
        p.SituacaoSlug,
        p.Titulo,
        p.Status.ToString(),
        p.DataInicio,
        p.DataAlvo,
        Utc(p.ConcluidoEm),
        p.TotalTarefas,
        p.TarefasConcluidas,
        Percentual(p.TotalTarefas, p.TarefasConcluidas),
        hoje is null ? null : p.DataAlvo.DayNumber - hoje.Value.DayNumber,
        p.Recorrente,
        p.Competencia);
}
