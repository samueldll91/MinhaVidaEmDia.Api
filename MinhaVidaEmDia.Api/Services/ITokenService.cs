using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiraEm) GerarAccessToken(Usuario usuario);
    string GerarRefreshToken();
    string CalcularHash(string token);
}
