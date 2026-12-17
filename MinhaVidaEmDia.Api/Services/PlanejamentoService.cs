using System.Globalization;
using MinhaVidaEmDia.Api.Dtos.Planejamentos;
using MinhaVidaEmDia.Api.Middleware;
using MinhaVidaEmDia.Api.Models;
using MinhaVidaEmDia.Api.Repositories;

namespace MinhaVidaEmDia.Api.Services;

public class PlanejamentoService : IPlanejamentoService
{
    private const string FormatoData = "yyyy-MM-dd";
    private const string FormatoMes = "yyyy-MM";

    private static readonly CultureInfo Cultura = CultureInfo.InvariantCulture;

    private static readonly string[] NomesDosMeses =
    {
        "janeiro", "fevereiro", "março", "abril", "maio", "junho",
        "julho", "agosto", "setembro", "outubro", "novembro", "dezembro"
    };

    private readonly IPlanejamentoRepository _repo;

    public PlanejamentoService(IPlanejamentoRepository repo) => _repo = repo;

    public async Task<PlanejamentoResponse> CriarRascunhoAsync(int usuarioId, CriarPlanejamentoRequest request)
    {
        var situacao = await _repo.ObterSituacaoAtivaPorSlugAsync(request.SituacaoSlug.Trim())
            ?? throw new NaoEncontradoException("Situação não encontrada.");

        return await CriarAPartirDeAsync(usuarioId, situacao, request.Respostas, null);
    }

    // "Começar o próximo mês": copia as respostas do mês anterior, troca o mês e abre um rascunho para conferir
    public async Task<PlanejamentoResponse> CriarProximoMesAsync(int usuarioId, int id)
    {
        var origem = await ObterOuFalharAsync(usuarioId, id);

        if (origem.Status == StatusPlanejamento.Rascunho)
            throw new ConflitoException("Ative o planejamento antes de começar o próximo mês.");

        var situacao = await _repo.ObterSituacaoPorIdAsync(origem.SituacaoId)
            ?? throw new NaoEncontradoException("Situação não encontrada.");

        if (!situacao.Recorrente || origem.Competencia is null)
            throw new ValidacaoException("Este planejamento não se repete por mês.");

        var perguntaMes = situacao.Perguntas.FirstOrDefault(p => p.Tipo == TipoPergunta.Mes)
            ?? throw new InvalidOperationException($"A situação '{situacao.Slug}' não tem uma pergunta do tipo Mes.");

        var proximoMes = origem.Competencia.Value.AddMonths(1).ToString(FormatoMes, Cultura);

        var respostas = origem.Respostas
            .Where(r => r.PerguntaId != perguntaMes.Id)
            .Select(r => new RespostaRequest { Chave = r.Pergunta.Chave, Valor = r.Valor })
            .ToList();

        respostas.Add(new RespostaRequest { Chave = perguntaMes.Chave, Valor = proximoMes });

        return await CriarAPartirDeAsync(usuarioId, situacao, respostas, origem.Id);
    }

    public async Task<PlanejamentoResponse> ObterAsync(int usuarioId, int id) =>
        ParaResponse(await ObterOuFalharAsync(usuarioId, id), null);

    public async Task<PlanejamentoResponse> AtualizarRespostasAsync(int usuarioId, int id, AtualizarRespostasRequest request)
    {
        var planejamento = await ObterOuFalharAsync(usuarioId, id);

        if (planejamento.Status != StatusPlanejamento.Rascunho)
            throw new ConflitoException("Só é possível ajustar as respostas de um rascunho.");

        var situacao = await _repo.ObterSituacaoPorIdAsync(planejamento.SituacaoId)
            ?? throw new NaoEncontradoException("Situação não encontrada.");

        var hoje = Hoje();
        var (respostas, ancora) = ValidarRespostas(situacao, request.Respostas, hoje);
        var competencia = CompetenciaDe(situacao, ancora);
        await GarantirMesLivreAsync(usuarioId, situacao, competencia);
        var plano = GerarPlano(situacao, respostas, ancora, hoje);

        planejamento.Titulo = TituloDe(situacao, ancora);
        planejamento.Competencia = competencia;

        await _repo.SubstituirConteudoAsync(
            planejamento, ancora, situacao.VersaoModelo, ParaEtapas(plano), ParaRespostas(respostas));

        return ParaResponse(await ObterOuFalharAsync(usuarioId, id), plano.TarefasAntecipadas);
    }

    public async Task<PlanejamentoResponse> AtivarAsync(int usuarioId, int id)
    {
        var planejamento = await ObterOuFalharAsync(usuarioId, id);

        if (planejamento.Status != StatusPlanejamento.Rascunho)
            throw new ConflitoException("Este planejamento já está ativo.");

        planejamento.Status = StatusPlanejamento.Ativo;
        planejamento.AtualizadoEm = DateTime.UtcNow;
        await _repo.SalvarAsync();

        return ParaResponse(planejamento, null);
    }

    public async Task ExcluirRascunhoAsync(int usuarioId, int id)
    {
        var planejamento = await ObterOuFalharAsync(usuarioId, id);

        if (planejamento.Status != StatusPlanejamento.Rascunho)
            throw new ConflitoException("Só é possível descartar um rascunho.");

        await _repo.RemoverAsync(planejamento);
    }

    // ---------- Apoio ----------

    private async Task<PlanejamentoResponse> CriarAPartirDeAsync(
        int usuarioId, Situacao situacao, List<RespostaRequest> enviadas, int? origemId)
    {
        var hoje = Hoje();
        var (respostas, ancora) = ValidarRespostas(situacao, enviadas, hoje);
        var competencia = CompetenciaDe(situacao, ancora);
        await GarantirMesLivreAsync(usuarioId, situacao, competencia);
        var plano = GerarPlano(situacao, respostas, ancora, hoje);

        // Cada pessoa mantém um rascunho por situação: o anterior é descartado
        await _repo.RemoverRascunhosAsync(usuarioId, situacao.Id);

        var planejamento = new Planejamento
        {
            UsuarioId = usuarioId,
            SituacaoId = situacao.Id,
            Titulo = TituloDe(situacao, ancora),
            Descricao = situacao.Descricao,
            DataInicio = hoje,
            DataAlvo = ancora,
            Status = StatusPlanejamento.Rascunho,
            Competencia = competencia,
            PlanejamentoOrigemId = origemId,
            VersaoModelo = situacao.VersaoModelo,
            Etapas = ParaEtapas(plano),
            Respostas = ParaRespostas(respostas)
        };

        await _repo.AdicionarAsync(planejamento);

        return ParaResponse(await ObterOuFalharAsync(usuarioId, planejamento.Id), plano.TarefasAntecipadas);
    }

    private async Task<Planejamento> ObterOuFalharAsync(int usuarioId, int id) =>
        await _repo.ObterDoUsuarioAsync(usuarioId, id)
            ?? throw new NaoEncontradoException("Planejamento não encontrado.");

    // "Hoje" no horário de Brasília (UTC-3, sem horário de verão desde 2019)
    private static DateOnly Hoje() => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-3));

    // Situações que se repetem por mês guardam o mês (primeiro dia) em "Competencia"
    private static DateOnly? CompetenciaDe(Situacao situacao, DateOnly ancora) =>
        situacao.Recorrente ? new DateOnly(ancora.Year, ancora.Month, 1) : null;

    private static string TituloDe(Situacao situacao, DateOnly ancora) =>
        situacao.Recorrente
            ? $"{situacao.Nome}: {NomesDosMeses[ancora.Month - 1]} de {ancora.Year}"
            : situacao.Nome;

    // Não existem dois planos da mesma situação no mesmo mês
    private async Task GarantirMesLivreAsync(int usuarioId, Situacao situacao, DateOnly? competencia)
    {
        if (competencia is null)
            return;

        if (await _repo.ExistePlanoNaoRascunhoAsync(usuarioId, situacao.Id, competencia.Value))
        {
            var mes = $"{NomesDosMeses[competencia.Value.Month - 1]} de {competencia.Value.Year}";
            throw new ConflitoException($"Você já tem um plano de {situacao.Nome} para {mes}.");
        }
    }

    private record RespostaValidada(int PerguntaId, string Valor);

    private static PlanoGerado GerarPlano(
        Situacao situacao, List<RespostaValidada> respostas, DateOnly ancora, DateOnly hoje) =>
        PlanoGenerator.Gerar(
            situacao.ModelosEtapa,
            ancora,
            hoje,
            respostas.ToDictionary(r => r.PerguntaId, r => r.Valor));

    private static (List<RespostaValidada> Respostas, DateOnly Ancora) ValidarRespostas(
        Situacao situacao, List<RespostaRequest> enviadas, DateOnly hoje)
    {
        var porChave = situacao.Perguntas.ToDictionary(p => p.Chave, StringComparer.OrdinalIgnoreCase);
        var validadas = new Dictionary<int, string>();

        foreach (var enviada in enviadas)
        {
            if (!porChave.TryGetValue(enviada.Chave.Trim(), out var pergunta))
                throw new ValidacaoException($"Pergunta desconhecida: {enviada.Chave}.");

            if (validadas.ContainsKey(pergunta.Id))
                throw new ValidacaoException($"A pergunta \"{pergunta.Texto}\" foi respondida mais de uma vez.");

            validadas[pergunta.Id] = NormalizarValor(pergunta, enviada.Valor.Trim(), hoje);
        }

        foreach (var obrigatoria in situacao.Perguntas.Where(p => p.Obrigatoria))
        {
            if (!validadas.ContainsKey(obrigatoria.Id))
                throw new ValidacaoException($"Responda a pergunta: {obrigatoria.Texto}");
        }

        // A data-âncora é a resposta da primeira pergunta do tipo Data (ex.: a data da mudança)
        // ou do tipo Mes (ex.: o mês das contas, que vira o primeiro dia do mês)
        var perguntaAncora = situacao.Perguntas
            .OrderBy(p => p.Ordem)
            .FirstOrDefault(p => p.Tipo == TipoPergunta.Data || p.Tipo == TipoPergunta.Mes)
            ?? throw new InvalidOperationException($"A situação '{situacao.Slug}' não tem pergunta do tipo Data ou Mes.");

        if (!validadas.TryGetValue(perguntaAncora.Id, out var textoAncora))
            throw new ValidacaoException($"Responda a pergunta: {perguntaAncora.Texto}");

        var ancora = perguntaAncora.Tipo == TipoPergunta.Mes
            ? DateOnly.ParseExact(textoAncora + "-01", FormatoData, Cultura)
            : DateOnly.ParseExact(textoAncora, FormatoData, Cultura);

        return (validadas.Select(v => new RespostaValidada(v.Key, v.Value)).ToList(), ancora);
    }

    // Confere se a resposta faz sentido para o tipo da pergunta e devolve o valor padronizado
    private static string NormalizarValor(Pergunta pergunta, string valor, DateOnly hoje)
    {
        switch (pergunta.Tipo)
        {
            case TipoPergunta.Data:
                if (!DateOnly.TryParseExact(valor, FormatoData, Cultura, DateTimeStyles.None, out var data))
                    throw new ValidacaoException("Informe a data no formato AAAA-MM-DD.");
                if (data < hoje || data > hoje.AddYears(2))
                    throw new ValidacaoException("Escolha uma data entre hoje e dois anos à frente.");
                return data.ToString(FormatoData, Cultura);

            case TipoPergunta.Mes:
                if (!DateOnly.TryParseExact(valor + "-01", FormatoData, Cultura, DateTimeStyles.None, out var mes))
                    throw new ValidacaoException("Informe o mês no formato AAAA-MM.");
                var primeiroDoMesAtual = new DateOnly(hoje.Year, hoje.Month, 1);
                if (mes < primeiroDoMesAtual || mes > primeiroDoMesAtual.AddMonths(12))
                    throw new ValidacaoException("Escolha um mês entre o atual e os próximos 12 meses.");
                return mes.ToString(FormatoMes, Cultura);

            case TipoPergunta.SimNao:
            case TipoPergunta.EscolhaUnica:
                var opcao = pergunta.Opcoes.FirstOrDefault(o =>
                        string.Equals(o.Valor, valor, StringComparison.OrdinalIgnoreCase))
                    ?? throw new ValidacaoException($"Resposta inválida para a pergunta: {pergunta.Texto}");
                return opcao.Valor;

            case TipoPergunta.Numero:
                if (pergunta.Minimo is not null || pergunta.Maximo is not null)
                {
                    var minimo = pergunta.Minimo ?? int.MinValue;
                    var maximo = pergunta.Maximo ?? int.MaxValue;

                    if (!int.TryParse(valor, NumberStyles.Integer, Cultura, out var inteiro)
                        || inteiro < minimo || inteiro > maximo)
                    {
                        var intervalo = pergunta.Minimo is not null && pergunta.Maximo is not null
                            ? $" de {minimo} a {maximo}"
                            : string.Empty;
                        throw new ValidacaoException(
                            $"Informe um número inteiro{intervalo} na pergunta: {pergunta.Texto}");
                    }

                    return inteiro.ToString(Cultura);
                }

                if (!decimal.TryParse(valor, NumberStyles.Number, Cultura, out _))
                    throw new ValidacaoException($"Informe um número na pergunta: {pergunta.Texto}");
                return valor;

            case TipoPergunta.Texto:
                return valor;

            default:
                throw new ValidacaoException("Este tipo de pergunta ainda não é suportado.");
        }
    }

    private static List<Etapa> ParaEtapas(PlanoGerado plano) =>
        plano.Etapas
            .Select(e => new Etapa
            {
                Titulo = e.Titulo,
                Ordem = e.Ordem,
                Tarefas = e.Tarefas
                    .Select(t => new Tarefa
                    {
                        Titulo = t.Titulo,
                        Descricao = t.Descricao,
                        Prioridade = t.Prioridade,
                        DataVencimento = t.DataVencimento
                    })
                    .ToList()
            })
            .ToList();

    private static List<RespostaUsuario> ParaRespostas(List<RespostaValidada> respostas) =>
        respostas
            .Select(r => new RespostaUsuario { PerguntaId = r.PerguntaId, Valor = r.Valor })
            .ToList();

    private static PlanejamentoResponse ParaResponse(Planejamento p, int? antecipadas)
    {
        var etapas = p.Etapas
            .OrderBy(e => e.Ordem)
            .Select(e => new EtapaResponse(
                e.Id, e.Titulo, e.Ordem,
                e.Tarefas
                    .OrderBy(t => t.DataVencimento)
                    .ThenByDescending(t => t.Prioridade)
                    .ThenBy(t => t.Id)
                    .Select(t => new TarefaResponse(
                        t.Id, t.Titulo, t.Descricao, t.Prioridade.ToString(), t.DataVencimento, t.Status.ToString()))
                    .ToList()))
            .ToList();

        var total = etapas.Sum(e => e.Tarefas.Count);
        var concluidas = p.Etapas.SelectMany(e => e.Tarefas).Count(t => t.Status == StatusTarefa.Concluida);
        var percentual = total == 0 ? 0 : (int)Math.Round(100.0 * concluidas / total);

        var respostas = p.Respostas
            .OrderBy(r => r.Pergunta.Ordem)
            .Select(r => new RespostaPlanejamentoResponse(r.Pergunta.Chave, r.Valor))
            .ToList();

        return new PlanejamentoResponse(
            p.Id, p.Situacao.Slug, p.Titulo, p.Descricao, p.Status.ToString(),
            p.DataInicio, p.DataAlvo, p.Situacao.Recorrente, p.Competencia,
            total, concluidas, percentual, antecipadas, respostas, etapas);
    }
}
