using Microsoft.AspNetCore.Mvc;

namespace MinhaVidaEmDia.Api.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (NegocioException ex)
        {
            // Erro esperado: a mensagem é amigável e pode ir para o usuário
            await ResponderAsync(context, ex.StatusCode, ex.Message);
        }
        catch (Exception ex)
        {
            // Erro inesperado: o detalhe técnico vai só para o log, nunca para o usuário
            _logger.LogError(ex, "Erro não tratado em {Metodo} {Caminho}", context.Request.Method, context.Request.Path);
            await ResponderAsync(context, StatusCodes.Status500InternalServerError,
                "Não conseguimos concluir sua solicitação. Tente novamente em instantes.");
        }
    }

    private static async Task ResponderAsync(HttpContext context, int status, string mensagem)
    {
        if (context.Response.HasStarted) return;

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = mensagem
        });
    }
}
