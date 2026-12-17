using MinhaVidaEmDia.Api.Dtos.Catalogo;
using MinhaVidaEmDia.Api.Dtos.Painel;
using MinhaVidaEmDia.Api.Middleware;
using MinhaVidaEmDia.Api.Models;
using MinhaVidaEmDia.Api.Repositories;

namespace MinhaVidaEmDia.Api.Services;

public class PainelService : IPainelService
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IPainelRepository _painel;
    private readonly ITarefaRepository _tarefas;
    private readonly ICatalogoRepository _catalogo;

    public PainelService(
        IUsuarioRepository usuarios,
        IPainelRepository painel,
        ITarefaRepository tarefas,
        ICatalogoRepository catalogo)
    {
        _usuarios = usuarios;
        _painel = painel;
        _tarefas = tarefas;
        _catalogo = catalogo;
    }

    // Tudo o que a tela inicial precisa, em uma chamada só
    public async Task<DashboardResponse> ObterDashboardAsync(int usuarioId)
    {
        var usuario = await _usuarios.ObterPorIdAsync(usuarioId)
            ?? throw new NaoEncontradoException("Usuário não encontrado.");

        var hoje = Relogio.Hoje();

        var emAndamento = await _painel.ListarPlanosAsync(usuarioId, StatusPlanejamento.Ativo, 20);

        // Prévias que a pessoa começou e ainda não ativou: a tela avisa para ela continuar
        var emPreparacao = await _painel.ListarPlanosAsync(usuarioId, StatusPlanejamento.Rascunho, 5);

        var totalAtrasadas = await _tarefas.ContarPorFiltroAsync(usuarioId, hoje, FiltroTarefa.Atrasadas);
        var atrasadas = await _tarefas.ListarAsync(usuarioId, hoje, FiltroTarefa.Atrasadas, null, 5);

        var totalHoje = await _tarefas.ContarPorFiltroAsync(usuarioId, hoje, FiltroTarefa.Hoje);
        var proximas = await _tarefas.ListarAsync(usuarioId, hoje, FiltroTarefa.Proximas, null, 5);

        // Recomendadas: situações do catálogo em que a pessoa ainda não tem um plano em andamento
        var slugsEmAndamento = emAndamento.Select(p => p.SituacaoSlug).ToHashSet();
        var categorias = await _catalogo.ListarCategoriasComSituacoesAsync();

        var recomendadas = categorias
            .SelectMany(c => c.Situacoes)
            .Where(s => !slugsEmAndamento.Contains(s.Slug))
            .OrderBy(s => s.Nome)
            .Take(3)
            .Select(s => new SituacaoResumoResponse(
                s.Slug, s.Nome, s.Descricao, s.Icone, s.TempoEstimadoDias, s.Recorrente))
            .ToList();

        var primeiroNome = usuario.Nome.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? usuario.Nome;

        return new DashboardResponse(
            primeiroNome,
            hoje,
            emAndamento.Select(p => Mapeamentos.ParaResumo(p, hoje)).ToList(),
            emPreparacao.Select(p => Mapeamentos.ParaResumo(p, hoje)).ToList(),
            totalAtrasadas,
            atrasadas.Select(Mapeamentos.ParaLista).ToList(),
            totalHoje,
            proximas.Select(Mapeamentos.ParaLista).ToList(),
            recomendadas);
    }

    public async Task<List<PlanoResumoResponse>> ListarHistoricoAsync(int usuarioId)
    {
        var concluidos = await _painel.ListarPlanosAsync(usuarioId, StatusPlanejamento.Concluido, 100);

        return concluidos.Select(p => Mapeamentos.ParaResumo(p, null)).ToList();
    }
}
