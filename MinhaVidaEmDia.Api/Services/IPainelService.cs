using MinhaVidaEmDia.Api.Dtos.Painel;

namespace MinhaVidaEmDia.Api.Services;

public interface IPainelService
{
    Task<DashboardResponse> ObterDashboardAsync(int usuarioId);
    Task<List<PlanoResumoResponse>> ListarHistoricoAsync(int usuarioId);
}
