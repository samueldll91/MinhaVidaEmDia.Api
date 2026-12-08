namespace MinhaVidaEmDia.Api.Dtos.Auth;

// Uso interno (Service -> Controller): carrega o refresh token para o Controller gravar no cookie
public record AuthResultado(AuthResponse Resposta, string RefreshToken, DateTime RefreshExpiraEm);
