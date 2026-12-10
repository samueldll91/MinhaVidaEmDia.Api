using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinhaVidaEmDia.Api.Dtos.Tarefas;
using MinhaVidaEmDia.Api.Services;

namespace MinhaVidaEmDia.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/tarefas")]
public class TarefasController : ControllerBase
{
    private readonly ITarefaService _tarefas;

    public TarefasController(ITarefaService tarefas) => _tarefas = tarefas;

    private int UsuarioId => int.Parse(User.FindFirstValue("sub")!);

    // filtro: pendentes (padrão), atrasadas, hoje, semana, proximas ou concluidas
    [HttpGet]
    [ProducesResponseType(typeof(List<TarefaListaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] string? filtro, [FromQuery] int? planejamentoId) =>
        Ok(await _tarefas.ListarAsync(UsuarioId, filtro, planejamentoId));

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TarefaListaResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Atualizar(int id, AtualizarTarefaRequest request) =>
        Ok(await _tarefas.AtualizarAsync(UsuarioId, id, request));

    [HttpPost("{id:int}/concluir")]
    [ProducesResponseType(typeof(TarefaResultadoResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Concluir(int id) =>
        Ok(await _tarefas.ConcluirAsync(UsuarioId, id));

    [HttpPost("{id:int}/reabrir")]
    [ProducesResponseType(typeof(TarefaResultadoResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Reabrir(int id) =>
        Ok(await _tarefas.ReabrirAsync(UsuarioId, id));
}
