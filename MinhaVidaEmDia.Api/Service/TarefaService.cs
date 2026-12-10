using MinhaVidaEmDia.Api.Dtos.Tarefas;
using MinhaVidaEmDia.Api.Middleware;
using MinhaVidaEmDia.Api.Models;
using MinhaVidaEmDia.Api.Repositories;

namespace MinhaVidaEmDia.Api.Services;

public class TarefaService : ITarefaService
{
    private const int LimiteLista = 200;

    private readonly ITarefaRepository _repo;

    public TarefaService(ITarefaRepository repo) => _repo = repo;

    public async Task<List<TarefaListaResponse>> ListarAsync(int usuarioId, string? filtro, int? planejamentoId)
    {
        var tarefas = await _repo.ListarAsync(
            usuarioId, Relogio.Hoje(), InterpretarFiltro(filtro), planejamentoId, LimiteLista);

        return tarefas.Select(Mapeamentos.ParaLista).ToList();
    }

    public Task<TarefaResultadoResponse> ConcluirAsync(int usuarioId, int id) =>
        AlterarStatusAsync(usuarioId, id, concluir: true);

    public Task<TarefaResultadoResponse> ReabrirAsync(int usuarioId, int id) =>
        AlterarStatusAsync(usuarioId, id, concluir: false);

    public async Task<TarefaListaResponse> AtualizarAsync(int usuarioId, int id, AtualizarTarefaRequest request)
    {
        var tarefa = await ObterOuFalharAsync(usuarioId, id);
        var plano = tarefa.Etapa.Planejamento;

        if (plano.Status == StatusPlanejamento.Rascunho)
            throw new ConflitoException("Ative o planejamento antes de editar tarefas.");

        if (plano.Status == StatusPlanejamento.Concluido)
            throw new ConflitoException("Este plano já foi concluído. Reabra uma tarefa para voltar a editá-lo.");

        var titulo = request.Titulo.Trim();
        if (titulo.Length < 2)
            throw new ValidacaoException("Informe um título com pelo menos 2 caracteres.");

        if (!Enum.TryParse<PrioridadeTarefa>(request.Prioridade.Trim(), true, out var prioridade)
            || !Enum.IsDefined(prioridade))
            throw new ValidacaoException("Prioridade inválida. Use Baixa, Media ou Alta.");

        var data = request.DataVencimento!.Value;
        if (data > Relogio.Hoje().AddYears(3))
            throw new ValidacaoException("Escolha uma data de até três anos à frente.");

        tarefa.Titulo = titulo;
        tarefa.Descricao = string.IsNullOrWhiteSpace(request.Descricao) ? null : request.Descricao.Trim();
        tarefa.Prioridade = prioridade;
        tarefa.DataVencimento = data;
        tarefa.AtualizadoEm = DateTime.UtcNow;

        await _repo.SalvarAsync();

        return Mapeamentos.ParaLista(tarefa);
    }

    // ---------- Apoio ----------

    private async Task<TarefaResultadoResponse> AlterarStatusAsync(int usuarioId, int id, bool concluir)
    {
        var tarefa = await ObterOuFalharAsync(usuarioId, id);
        var plano = tarefa.Etapa.Planejamento;

        if (plano.Status == StatusPlanejamento.Rascunho)
            throw new ConflitoException("Ative o planejamento antes de marcar tarefas.");

        var agora = DateTime.UtcNow;

        // Repetir a mesma ação não muda nada (concluir uma tarefa já concluída, por exemplo)
        if (concluir && tarefa.Status != StatusTarefa.Concluida)
        {
            tarefa.Status = StatusTarefa.Concluida;
            tarefa.ConcluidaEm = agora;
            tarefa.AtualizadoEm = agora;
        }
        else if (!concluir && tarefa.Status != StatusTarefa.Pendente)
        {
            tarefa.Status = StatusTarefa.Pendente;
            tarefa.ConcluidaEm = null;
            tarefa.AtualizadoEm = agora;
        }

        // O progresso é sempre calculado, nunca gravado: assim não existe número desatualizado
        var (total, concluidasOutras) = await _repo.ContarAsync(plano.Id, tarefa.Id);
        var concluidas = concluidasOutras + (tarefa.Status == StatusTarefa.Concluida ? 1 : 0);

        // Última tarefa concluída: o plano se conclui sozinho. Reabrir uma tarefa: o plano volta a andamento.
        if (concluidas == total && plano.Status == StatusPlanejamento.Ativo)
        {
            plano.Status = StatusPlanejamento.Concluido;
            plano.ConcluidoEm = agora;
            plano.AtualizadoEm = agora;
        }
        else if (concluidas < total && plano.Status == StatusPlanejamento.Concluido)
        {
            plano.Status = StatusPlanejamento.Ativo;
            plano.ConcluidoEm = null;
            plano.AtualizadoEm = agora;
        }

        await _repo.SalvarAsync();

        var progresso = new ProgressoPlanoResponse(
            plano.Id, plano.Status.ToString(), total, concluidas, Mapeamentos.Percentual(total, concluidas));

        return new TarefaResultadoResponse(Mapeamentos.ParaLista(tarefa), progresso);
    }

    private async Task<Tarefa> ObterOuFalharAsync(int usuarioId, int id) =>
        await _repo.ObterDoUsuarioAsync(usuarioId, id)
            ?? throw new NaoEncontradoException("Tarefa não encontrada.");

    private static FiltroTarefa InterpretarFiltro(string? filtro)
    {
        if (string.IsNullOrWhiteSpace(filtro))
            return FiltroTarefa.Pendentes;

        if (Enum.TryParse<FiltroTarefa>(filtro.Trim(), true, out var resultado) && Enum.IsDefined(resultado))
            return resultado;

        throw new ValidacaoException(
            "Filtro inválido. Use: pendentes, atrasadas, hoje, semana, proximas ou concluidas.");
    }
}
