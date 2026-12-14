using MinhaVidaEmDia.Api.Dtos.Catalogo;
using MinhaVidaEmDia.Api.Middleware;
using MinhaVidaEmDia.Api.Models;
using MinhaVidaEmDia.Api.Repositories;

namespace MinhaVidaEmDia.Api.Services;

public class CatalogoService : ICatalogoService
{
    private readonly ICatalogoRepository _repo;

    public CatalogoService(ICatalogoRepository repo) => _repo = repo;

    public async Task<List<CategoriaResponse>> ListarCategoriasAsync()
    {
        var categorias = await _repo.ListarCategoriasComSituacoesAsync();

        return categorias
            .Where(c => c.Situacoes.Count > 0)
            .Select(c => new CategoriaResponse(
                c.Id, c.Nome, c.Icone,
                c.Situacoes.OrderBy(s => s.Nome).Select(ParaResumo).ToList()))
            .ToList();
    }

    public async Task<SituacaoDetalheResponse> ObterSituacaoAsync(string slug)
    {
        var s = await ObterSituacaoOuFalharAsync(slug);

        return new SituacaoDetalheResponse(
            s.Slug, s.Nome, s.Descricao, s.Icone, s.Categoria.Nome,
            s.TempoEstimadoDias, s.Recorrente,
            s.ModelosEtapa.OrderBy(e => e.Ordem).Select(e => e.Titulo).ToList());
    }

    public async Task<List<PerguntaResponse>> ListarPerguntasAsync(string slug)
    {
        await ObterSituacaoOuFalharAsync(slug);

        var perguntas = await _repo.ListarPerguntasAsync(slug);

        return perguntas
            .Select(p => new PerguntaResponse(
                p.Chave, p.Texto, p.Explicacao, p.Tipo.ToString(), p.Obrigatoria, p.Minimo, p.Maximo,
                p.Opcoes.OrderBy(o => o.Ordem).Select(o => new OpcaoResponse(o.Valor, o.Rotulo)).ToList()))
            .ToList();
    }

    private async Task<Situacao> ObterSituacaoOuFalharAsync(string slug) =>
        await _repo.ObterSituacaoAtivaAsync(slug)
            ?? throw new NaoEncontradoException("Situação não encontrada.");

    private static SituacaoResumoResponse ParaResumo(Situacao s) =>
        new(s.Slug, s.Nome, s.Descricao, s.Icone, s.TempoEstimadoDias, s.Recorrente);
}
