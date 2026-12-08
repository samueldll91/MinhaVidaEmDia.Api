namespace MinhaVidaEmDia.Api.Dtos.Auth;

// O que a API devolve no JSON. O refresh token NÃO está aqui: ele vai só no cookie.
public record AuthResponse(string AccessToken, DateTime ExpiraEm, UsuarioResponse Usuario);
