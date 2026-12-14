using MinhaVidaEmDia.Api.Models;

namespace MinhaVidaEmDia.Api.Data;

// Formato dos arquivos JSON da pasta Data/Catalogo (uma situação por arquivo)
public class CatalogoArquivo
{
    public CategoriaJson Categoria { get; set; } = new();
    public SituacaoJson Situacao { get; set; } = new();
    public List<PerguntaJson> Perguntas { get; set; } = new();
    public List<EtapaJson> Etapas { get; set; } = new();
}

public class CategoriaJson
{
    public string Nome { get; set; } = string.Empty;
    public string Icone { get; set; } = string.Empty;
    public int Ordem { get; set; }
}

public class SituacaoJson
{
    public string Slug { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Icone { get; set; } = string.Empty;
    public int? TempoEstimadoDias { get; set; }
    public bool Recorrente { get; set; }
    public int Versao { get; set; } = 1;
}

public class PerguntaJson
{
    public string Chave { get; set; } = string.Empty;
    public string Texto { get; set; } = string.Empty;
    public string? Explicacao { get; set; }
    public TipoPergunta Tipo { get; set; }
    public bool Obrigatoria { get; set; } = true;
    public int? Minimo { get; set; }
    public int? Maximo { get; set; }
    public List<OpcaoJson> Opcoes { get; set; } = new();
}

public class OpcaoJson
{
    public string Valor { get; set; } = string.Empty;
    public string Rotulo { get; set; } = string.Empty;
}

public class EtapaJson
{
    public string Titulo { get; set; } = string.Empty;
    public List<TarefaJson> Tarefas { get; set; } = new();
}

public class TarefaJson
{
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public PrioridadeTarefa Prioridade { get; set; }
    public int OffsetDias { get; set; }
    public CondicaoJson? Condicao { get; set; }

    // Chave da pergunta cuja resposta é o dia do mês em que a tarefa acontece
    public string? DiaDoMes { get; set; }
}

public class CondicaoJson
{
    public string Pergunta { get; set; } = string.Empty;
    public string Valor { get; set; } = string.Empty;
}
