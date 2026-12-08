namespace MinhaVidaEmDia.Api.Services;

// Lido da seção "Jwt" do secrets.json
public class JwtSettings
{
    public string Chave { get; set; } = string.Empty;
    public string Emissor { get; set; } = "MinhaVidaEmDia";
    public string Audiencia { get; set; } = "MinhaVidaEmDia.Web";
    public int MinutosAccessToken { get; set; } = 15;
    public int DiasRefreshToken { get; set; } = 30;
}
