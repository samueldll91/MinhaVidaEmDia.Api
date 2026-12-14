using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinhaVidaEmDia.Api.Dtos.Planejamentos;
using MinhaVidaEmDia.Api.Services;

namespace MinhaVidaEmDia.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/planejamentos")]
public class PlanejamentosController : ControllerBase
{
    private readonly IPlanejamentoService _planejamentos;

    public PlanejamentosController(IPlanejamentoService planejamentos) => _planejamentos = planejamentos;

    // O id da pessoa vem do token validado, nunca de um parâmetro enviado pelo cliente
    private int UsuarioId => int.Parse(User.FindFirstValue("sub")!);

    [HttpPost]
    [ProducesResponseType(typeof(PlanejamentoResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Criar(CriarPlanejamentoRequest request)
    {
        var resposta = await _planejamentos.CriarRascunhoAsync(UsuarioId, request);
        return CreatedAtAction(nameof(Obter), new { id = resposta.Id }, resposta);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PlanejamentoResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Obter(int id) =>
        Ok(await _planejamentos.ObterAsync(UsuarioId, id));

    [HttpPut("{id:int}/respostas")]
    [ProducesResponseType(typeof(PlanejamentoResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> AtualizarRespostas(int id, AtualizarRespostasRequest request) =>
        Ok(await _planejamentos.AtualizarRespostasAsync(UsuarioId, id, request));

    [HttpPost("{id:int}/ativar")]
    [ProducesResponseType(typeof(PlanejamentoResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Ativar(int id) =>
        Ok(await _planejamentos.AtivarAsync(UsuarioId, id));

    // Situações que se repetem por mês (ex.: Contas do mês): abre o rascunho do mês seguinte
    [HttpPost("{id:int}/proximo-mes")]
    [ProducesResponseType(typeof(PlanejamentoResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> ProximoMes(int id)
    {
        var resposta = await _planejamentos.CriarProximoMesAsync(UsuarioId, id);
        return CreatedAtAction(nameof(Obter), new { id = resposta.Id }, resposta);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Excluir(int id)
    {
        await _planejamentos.ExcluirRascunhoAsync(UsuarioId, id);
        return NoContent();
    }
}
