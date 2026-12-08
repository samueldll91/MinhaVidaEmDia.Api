using Microsoft.EntityFrameworkCore;
using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Catálogo
    public DbSet<Categoria> Categorias { get; set; } = null!;
    public DbSet<Situacao> Situacoes { get; set; } = null!;
    public DbSet<Pergunta> Perguntas { get; set; } = null!;
    public DbSet<OpcaoPergunta> OpcoesPerguntas { get; set; } = null!;
    public DbSet<ModeloEtapa> ModelosEtapa { get; set; } = null!;
    public DbSet<ModeloTarefa> ModelosTarefa { get; set; } = null!;

    // Dados do usuário
    public DbSet<Usuario> Usuarios { get; set; } = null!;
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    public DbSet<Planejamento> Planejamentos { get; set; } = null!;
    public DbSet<RespostaUsuario> RespostasUsuario { get; set; } = null!;
    public DbSet<Etapa> Etapas { get; set; } = null!;
    public DbSet<Tarefa> Tarefas { get; set; } = null!;
}
