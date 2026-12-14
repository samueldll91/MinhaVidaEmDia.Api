using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Repositories;

public interface IPlanejamentoRepository
{
    Task<Situacao?> ObterSituacaoAtivaPorSlugAsync(string slug);
    Task<Situacao?> ObterSituacaoPorIdAsync(int id);

    Task<Planejamento?> ObterDoUsuarioAsync(int usuarioId, int id);
    Task RemoverRascunhosAsync(int usuarioId, int situacaoId);
    Task<bool> ExistePlanoNaoRascunhoAsync(int usuarioId, int situacaoId, DateOnly competencia);
    Task AdicionarAsync(Planejamento planejamento);
    Task SubstituirConteudoAsync(Planejamento planejamento, DateOnly dataAlvo, int versaoModelo,
        List<Etapa> etapas, List<RespostaUsuario> respostas);
    Task SalvarAsync();
    Task RemoverAsync(Planejamento planejamento);
}
