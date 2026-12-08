namespace MinhaVidaEmDia.Api.Models;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Icone { get; set; } = string.Empty;
    public int Ordem { get; set; }

    public List<Situacao> Situacoes { get; set; } = new();
}
