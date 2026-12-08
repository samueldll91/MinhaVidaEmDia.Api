using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinhaVidaEmDia.Api.Dtos.Catalogo;
using MinhaVidaEmDia.Api.Services;

namespace MinhaVidaEmDia.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class CatalogoController : ControllerBase
{
    private readonly ICatalogoService _catalogo;

    public CatalogoController(ICatalogoService catalogo) => _catalogo = catalogo;

    [HttpGet("categorias")]
    [ProducesResponseType(typeof(List<CategoriaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarCategorias() =>
        Ok(await _catalogo.ListarCategoriasAsync());

    [HttpGet("situacoes/{slug}")]
    [ProducesResponseType(typeof(SituacaoDetalheResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterSituacao(string slug) =>
        Ok(await _catalogo.ObterSituacaoAsync(slug));

    [HttpGet("situacoes/{slug}/perguntas")]
    [ProducesResponseType(typeof(List<PerguntaResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarPerguntas(string slug) =>
        Ok(await _catalogo.ListarPerguntasAsync(slug));
}
