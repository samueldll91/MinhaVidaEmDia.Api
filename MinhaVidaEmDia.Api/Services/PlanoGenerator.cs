using System.Globalization;
using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Services;

public record TarefaGerada(string Titulo, string? Descricao, PrioridadeTarefa Prioridade, DateOnly DataVencimento);

public record EtapaGerada(string Titulo, int Ordem, List<TarefaGerada> Tarefas);

public record PlanoGerado(List<EtapaGerada> Etapas, int TarefasAntecipadas);

// Transforma o modelo da situação + as respostas da pessoa em etapas e tarefas com datas.
// Não acessa banco nem relógio: recebe tudo pronto, o que deixa as regras fáceis de conferir.
public static class PlanoGenerator
{
    public static PlanoGerado Gerar(
        IEnumerable<ModeloEtapa> modelos,
        DateOnly dataAncora,
        DateOnly hoje,
        IReadOnlyDictionary<int, string> respostasPorPerguntaId)
    {
        var etapas = new List<EtapaGerada>();
        var antecipadas = 0;
        var ordem = 0;

        foreach (var modeloEtapa in modelos.OrderBy(e => e.Ordem))
        {
            var tarefas = new List<TarefaGerada>();

            foreach (var modelo in modeloEtapa.ModelosTarefa.OrderBy(m => m.Id))
            {
                if (!Aplica(modelo, respostasPorPerguntaId))
                    continue;

                if (!TentarCalcularVencimento(modelo, dataAncora, respostasPorPerguntaId, out var vencimento))
                    continue;

                // Se o prazo já passou, a tarefa é antecipada para hoje
                if (vencimento < hoje)
                {
                    vencimento = hoje;
                    antecipadas++;
                }

                tarefas.Add(new TarefaGerada(modelo.Titulo, modelo.Descricao, modelo.Prioridade, vencimento));
            }

            // Etapa sem nenhuma tarefa aplicável não aparece no plano
            if (tarefas.Count == 0)
                continue;

            var ordenadas = tarefas
                .OrderBy(t => t.DataVencimento)
                .ThenByDescending(t => t.Prioridade)
                .ToList();

            etapas.Add(new EtapaGerada(modeloEtapa.Titulo, ++ordem, ordenadas));
        }

        return new PlanoGerado(etapas, antecipadas);
    }

    // Tarefa sem condição vale para todos. Com condição, só entra se a resposta bater.
    private static bool Aplica(ModeloTarefa modelo, IReadOnlyDictionary<int, string> respostas)
    {
        if (modelo.PerguntaCondicaoId is null)
            return true;

        return respostas.TryGetValue(modelo.PerguntaCondicaoId.Value, out var valor)
            && string.Equals(valor, modelo.ValorCondicao, StringComparison.OrdinalIgnoreCase);
    }

    // Duas formas de calcular a data:
    // 1) padrão: data-âncora + deslocamento (ex.: 30 dias antes da mudança)
    // 2) por dia do mês: o dia respondido pela pessoa, dentro do mês da âncora, + deslocamento
    //    (ex.: vencimento no dia 15, conferir 3 dias antes). Sem resposta, a tarefa não se aplica.
    private static bool TentarCalcularVencimento(
        ModeloTarefa modelo,
        DateOnly dataAncora,
        IReadOnlyDictionary<int, string> respostas,
        out DateOnly vencimento)
    {
        if (modelo.PerguntaDiaId is null)
        {
            vencimento = dataAncora.AddDays(modelo.OffsetDias);
            return true;
        }

        if (!respostas.TryGetValue(modelo.PerguntaDiaId.Value, out var texto)
            || !int.TryParse(texto, NumberStyles.Integer, CultureInfo.InvariantCulture, out var dia))
        {
            vencimento = default;
            return false;
        }

        // Dia 31 em fevereiro vira o último dia do mês
        var diasNoMes = DateTime.DaysInMonth(dataAncora.Year, dataAncora.Month);
        var diaDoMes = Math.Clamp(dia, 1, diasNoMes);

        vencimento = new DateOnly(dataAncora.Year, dataAncora.Month, diaDoMes).AddDays(modelo.OffsetDias);
        return true;
    }
}
