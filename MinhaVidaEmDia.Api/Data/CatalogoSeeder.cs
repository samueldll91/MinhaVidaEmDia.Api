using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Data;

// Lê os arquivos JSON de Data/Catalogo e grava o conteúdo no banco quando a API inicia.
// Rodar de novo não duplica nada: só atualiza quando a "versao" do JSON é maior que a do banco.
public class CatalogoSeeder
{
    private static readonly JsonSerializerOptions OpcoesJson = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<CatalogoSeeder> _logger;

    public CatalogoSeeder(AppDbContext db, IWebHostEnvironment env, ILogger<CatalogoSeeder> logger)
    {
        _db = db;
        _env = env;
        _logger = logger;
    }

    public async Task ExecutarAsync()
    {
        var pasta = Path.Combine(_env.ContentRootPath, "Data", "Catalogo");

        if (!Directory.Exists(pasta))
        {
            _logger.LogWarning("Pasta do catálogo não encontrada: {Pasta}", pasta);
            return;
        }

        foreach (var arquivo in Directory.GetFiles(pasta, "*.json").OrderBy(f => f))
        {
            var json = await File.ReadAllTextAsync(arquivo);
            var dados = JsonSerializer.Deserialize<CatalogoArquivo>(json, OpcoesJson)
                ?? throw new InvalidOperationException($"Arquivo de catálogo inválido: {Path.GetFileName(arquivo)}");

            await ImportarAsync(dados, Path.GetFileName(arquivo));
        }
    }

    private async Task ImportarAsync(CatalogoArquivo dados, string nomeArquivo)
    {
        var s = dados.Situacao;

        var existente = await _db.Situacoes
            .Include(x => x.Perguntas).ThenInclude(p => p.Opcoes)
            .Include(x => x.ModelosEtapa).ThenInclude(e => e.ModelosTarefa)
            .FirstOrDefaultAsync(x => x.Slug == s.Slug);

        // Banco já está na versão do arquivo (ou mais nova): nada a fazer
        if (existente is not null && existente.VersaoModelo >= s.Versao)
            return;

        // Categoria (identificada pelo nome)
        var c = dados.Categoria;
        var categoria = await _db.Categorias.FirstOrDefaultAsync(x => x.Nome == c.Nome);
        if (categoria is null)
        {
            categoria = new Categoria();
            _db.Categorias.Add(categoria);
        }
        categoria.Nome = c.Nome;
        categoria.Icone = c.Icone;
        categoria.Ordem = c.Ordem;

        // Situação
        var situacao = existente ?? new Situacao { Slug = s.Slug };
        if (existente is null) _db.Situacoes.Add(situacao);

        situacao.Categoria = categoria;
        situacao.Nome = s.Nome;
        situacao.Descricao = s.Descricao;
        situacao.Icone = s.Icone;
        situacao.TempoEstimadoDias = s.TempoEstimadoDias;
        situacao.Recorrente = s.Recorrente;
        situacao.VersaoModelo = s.Versao;

        // Perguntas: atualizadas pela "chave", nunca apagadas, porque as respostas dos usuários apontam para elas
        var perguntasPorChave = new Dictionary<string, Pergunta>();

        for (var i = 0; i < dados.Perguntas.Count; i++)
        {
            var p = dados.Perguntas[i];

            var pergunta = situacao.Perguntas.FirstOrDefault(x => x.Chave == p.Chave);
            if (pergunta is null)
            {
                pergunta = new Pergunta { Chave = p.Chave };
                situacao.Perguntas.Add(pergunta);
            }

            pergunta.Texto = p.Texto;
            pergunta.Explicacao = p.Explicacao;
            pergunta.Tipo = p.Tipo;
            pergunta.Obrigatoria = p.Obrigatoria;
            pergunta.Minimo = p.Minimo;
            pergunta.Maximo = p.Maximo;
            pergunta.Ordem = i + 1;

            // As opções podem ser recriadas: a resposta do usuário guarda só o valor, não a opção
            _db.OpcoesPerguntas.RemoveRange(pergunta.Opcoes.ToList());
            for (var j = 0; j < p.Opcoes.Count; j++)
            {
                pergunta.Opcoes.Add(new OpcaoPergunta
                {
                    Valor = p.Opcoes[j].Valor,
                    Rotulo = p.Opcoes[j].Rotulo,
                    Ordem = j + 1
                });
            }

            perguntasPorChave[p.Chave] = pergunta;
        }

        // Etapas e tarefas do modelo: podem ser recriadas, porque os planos dos usuários são cópias
        _db.ModelosEtapa.RemoveRange(situacao.ModelosEtapa.ToList());

        for (var i = 0; i < dados.Etapas.Count; i++)
        {
            var e = dados.Etapas[i];
            var etapa = new ModeloEtapa { Titulo = e.Titulo, Ordem = i + 1 };

            foreach (var t in e.Tarefas)
            {
                var tarefa = new ModeloTarefa
                {
                    Titulo = t.Titulo,
                    Descricao = t.Descricao,
                    Prioridade = t.Prioridade,
                    OffsetDias = t.OffsetDias
                };

                if (t.Condicao is not null)
                {
                    if (!perguntasPorChave.TryGetValue(t.Condicao.Pergunta, out var perguntaCondicao))
                        throw new InvalidOperationException(
                            $"{nomeArquivo}: a tarefa '{t.Titulo}' usa a pergunta '{t.Condicao.Pergunta}', que não existe.");

                    tarefa.PerguntaCondicao = perguntaCondicao;
                    tarefa.ValorCondicao = t.Condicao.Valor;
                }

                if (t.DiaDoMes is not null)
                {
                    if (!perguntasPorChave.TryGetValue(t.DiaDoMes, out var perguntaDia))
                        throw new InvalidOperationException(
                            $"{nomeArquivo}: a tarefa '{t.Titulo}' usa o dia da pergunta '{t.DiaDoMes}', que não existe.");

                    tarefa.PerguntaDia = perguntaDia;
                }

                etapa.ModelosTarefa.Add(tarefa);
            }

            situacao.ModelosEtapa.Add(etapa);
        }

        await _db.SaveChangesAsync();
        _logger.LogInformation("Catálogo: situação '{Slug}' importada na versão {Versao}.", s.Slug, s.Versao);
    }
}
