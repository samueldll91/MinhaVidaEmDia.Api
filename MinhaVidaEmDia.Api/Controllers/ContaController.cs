using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MinhaVidaEmDia.Api.Dtos.Conta;
using MinhaVidaEmDia.Api.Services;

namespace MinhaVidaEmDia.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/conta")]
public class ContaController : ControllerBase
{
    // Mesmos valores do AuthController: precisam bater para o cookie ser apagado
    private const string CookieRefresh = "mvd_refresh";
    private const string CaminhoCookie = "/api/auth";

    private readonly IContaService _conta;

    public ContaController(IContaService conta) => _conta = conta;

    private int UsuarioId => int.Parse(User.FindFirstValue("sub")!);

    // POST em vez de DELETE: alguns navegadores e proxies descartam o corpo de um DELETE
    [HttpPost("excluir")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Excluir(ExcluirContaRequest request)
    {
        await _conta.ExcluirAsync(UsuarioId, request.Senha);

        Response.Cookies.Delete(CookieRefresh, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = CaminhoCookie
        });

        return NoContent();
    }
}
