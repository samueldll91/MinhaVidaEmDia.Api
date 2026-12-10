using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinhaVidaEmDia.Api.Dtos.Painel;
using MinhaVidaEmDia.Api.Services;

namespace MinhaVidaEmDia.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class PainelController : ControllerBase
{
    private readonly IPainelService _painel;

    public PainelController(IPainelService painel) => _painel = painel;

    private int UsuarioId => int.Parse(User.FindFirstValue("sub")!);

    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(DashboardResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Dashboard() =>
        Ok(await _painel.ObterDashboardAsync(UsuarioId));

    [HttpGet("historico")]
    [ProducesResponseType(typeof(List<PlanoResumoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Historico() =>
        Ok(await _painel.ListarHistoricoAsync(UsuarioId));
}
