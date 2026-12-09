using System.Globalization;
using MinhaVidaEmDia.Api.Dtos.Planejamentos;
using MinhaVidaEmDia.Api.Middleware;
using MinhaVidaEmDia.Api.Models;
using MinhaVidaEmDia.Api.Repositories;

namespace MinhaVidaEmDia.Api.Services;

public class PlanejamentoService : IPlanejamentoService
{
    private const string FormatoData = "yyyy-MM-dd";

    private readonly IPlanejamentoRepository _repo;

    public PlanejamentoService(IPlanejamentoRepository repo) => _repo = repo;

    public async Task<PlanejamentoResponse> CriarRascunhoAsync(int usuarioId, CriarPlanejamentoRequest request)
    {
        var situacao = await _repo.ObterSituacaoAtivaPorSlugAsync(request.SituacaoSlug.Trim())
            ?? throw new NaoEncontradoException("Situação não encontrada.");

        var hoje = Hoje();
        var (respostas, ancora) = ValidarRespostas(situacao, request.Respostas, hoje);
        var plano = GerarPlano(situacao, respostas, ancora, hoje);

        // Cada pessoa mantém um rascunho por situação: o anterior é descartado
        await _repo.RemoverRascunhosAsync(usuarioId, situacao.Id);

        var planejamento = new Planejamento
        {
            UsuarioId = usuarioId,
            SituacaoId = situacao.Id,
            Titulo = situacao.Nome,
            Descricao = situacao.Descricao,
            DataInicio = hoje,
            DataAlvo = ancora,
            Status = StatusPlanejamento.Rascunho,
            VersaoModelo = situacao.VersaoModelo,
            Etapas = ParaEtapas(plano),
            Respostas = ParaRespostas(respostas)
        };

        await _repo.AdicionarAsync(planejamento);

        return ParaResponse(await ObterOuFalharAsync(usuarioId, planejamento.Id), plano.TarefasAntecipadas);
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
        var plano = GerarPlano(situacao, respostas, ancora, hoje);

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

    private async Task<Planejamento> ObterOuFalharAsync(int usuarioId, int id) =>
        await _repo.ObterDoUsuarioAsync(usuarioId, id)
            ?? throw new NaoEncontradoException("Planejamento não encontrado.");

    // "Hoje" no horário de Brasília (UTC-3, sem horário de verão desde 2019)
    private static DateOnly Hoje() => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-3));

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

        // A data-âncora é a resposta da pergunta do tipo Data (ex.: a data da mudança)
        var perguntaData = situacao.Perguntas
            .OrderBy(p => p.Ordem)
            .FirstOrDefault(p => p.Tipo == TipoPergunta.Data)
            ?? throw new InvalidOperationException($"A situação '{situacao.Slug}' não tem uma pergunta do tipo Data.");

        if (!validadas.TryGetValue(perguntaData.Id, out var textoData))
            throw new ValidacaoException($"Responda a pergunta: {perguntaData.Texto}");

        var ancora = DateOnly.ParseExact(textoData, FormatoData, CultureInfo.InvariantCulture);

        return (validadas.Select(v => new RespostaValidada(v.Key, v.Value)).ToList(), ancora);
    }

    // Confere se a resposta faz sentido para o tipo da pergunta e devolve o valor padronizado
    private static string NormalizarValor(Pergunta pergunta, string valor, DateOnly hoje)
    {
        switch (pergunta.Tipo)
        {
            case TipoPergunta.Data:
                if (!DateOnly.TryParseExact(valor, FormatoData, CultureInfo.InvariantCulture, DateTimeStyles.None, out var data))
                    throw new ValidacaoException("Informe a data no formato AAAA-MM-DD.");
                if (data < hoje || data > hoje.AddYears(2))
                    throw new ValidacaoException("Escolha uma data entre hoje e dois anos à frente.");
                return data.ToString(FormatoData, CultureInfo.InvariantCulture);

            case TipoPergunta.SimNao:
            case TipoPergunta.EscolhaUnica:
                var opcao = pergunta.Opcoes.FirstOrDefault(o =>
                        string.Equals(o.Valor, valor, StringComparison.OrdinalIgnoreCase))
                    ?? throw new ValidacaoException($"Resposta inválida para a pergunta: {pergunta.Texto}");
                return opcao.Valor;

            case TipoPergunta.Numero:
                if (!decimal.TryParse(valor, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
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
            p.DataInicio, p.DataAlvo, total, concluidas, percentual, antecipadas, respostas, etapas);
    }
}
