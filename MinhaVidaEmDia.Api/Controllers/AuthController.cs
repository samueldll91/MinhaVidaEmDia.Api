using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MinhaVidaEmDia.Api.Dtos.Auth;
using MinhaVidaEmDia.Api.Middleware;
using MinhaVidaEmDia.Api.Services;

namespace MinhaVidaEmDia.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private const string CookieRefresh = "mvd_refresh";
    private const string CaminhoCookie = "/api/auth";

    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [EnableRateLimiting("auth")]
    [HttpPost("cadastro")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Cadastro(CadastroRequest request)
    {
        var resultado = await _auth.CadastrarAsync(request);
        DefinirCookie(resultado);
        return StatusCode(StatusCodes.Status201Created, resultado.Resposta);
    }

    [EnableRateLimiting("auth")]
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var resultado = await _auth.LoginAsync(request);
        DefinirCookie(resultado);
        return Ok(resultado.Resposta);
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Refresh()
    {
        try
        {
            var resultado = await _auth.RenovarAsync(Request.Cookies[CookieRefresh]);
            DefinirCookie(resultado);
            return Ok(resultado.Resposta);
        }
        catch (NaoAutorizadoException)
        {
            RemoverCookie();
            throw;
        }
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout()
    {
        await _auth.LogoutAsync(Request.Cookies[CookieRefresh]);
        RemoverCookie();
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Me()
    {
        // O id vem do token validado, nunca de um parâmetro enviado pelo cliente
        var usuarioId = int.Parse(User.FindFirstValue("sub")!);
        return Ok(await _auth.ObterUsuarioAsync(usuarioId));
    }

    private void DefinirCookie(AuthResultado resultado)
    {
        Response.Cookies.Append(CookieRefresh, resultado.RefreshToken, new CookieOptions
        {
            HttpOnly = true,                 // JavaScript não consegue ler
            Secure = true,                   // só trafega por HTTPS
            SameSite = SameSiteMode.Strict,  // não é enviado em requisições vindas de outros sites
            Path = CaminhoCookie,            // só é enviado para /api/auth
            Expires = resultado.RefreshExpiraEm
        });
    }

    private void RemoverCookie()
    {
        Response.Cookies.Delete(CookieRefresh, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = CaminhoCookie
        });
    }
}
