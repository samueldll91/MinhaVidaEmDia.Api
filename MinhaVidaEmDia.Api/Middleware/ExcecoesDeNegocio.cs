namespace MinhaVidaEmDia.Api.Middleware;

// Exceções que os Services lançam. O ExceptionMiddleware transforma cada uma na resposta HTTP certa.
public abstract class NegocioException : Exception
{
    public int StatusCode { get; }

    protected NegocioException(string mensagem, int statusCode) : base(mensagem)
    {
        StatusCode = statusCode;
    }
}

public class ValidacaoException : NegocioException
{
    public ValidacaoException(string mensagem) : base(mensagem, 400) { }
}

public class NaoAutorizadoException : NegocioException
{
    public NaoAutorizadoException(string mensagem) : base(mensagem, 401) { }
}

public class NaoEncontradoException : NegocioException
{
    public NaoEncontradoException(string mensagem) : base(mensagem, 404) { }
}

public class ConflitoException : NegocioException
{
    public ConflitoException(string mensagem) : base(mensagem, 409) { }
}
