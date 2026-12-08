using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MinhaVidaEmDia.Api.Models;

[Index(nameof(Slug), IsUnique = true)]
public class Situacao
{
    public int Id { get; set; }
    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;

    [MaxLength(100)]
    public string Slug { get; set; } = string.Empty;

    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Icone { get; set; } = string.Empty;
    public int? TempoEstimadoDias { get; set; }
    public bool Recorrente { get; set; }
    public bool Ativa { get; set; } = true;
    public int VersaoModelo { get; set; } = 1;

    public List<Pergunta> Perguntas { get; set; } = new();
    public List<ModeloEtapa> ModelosEtapa { get; set; } = new();
}
