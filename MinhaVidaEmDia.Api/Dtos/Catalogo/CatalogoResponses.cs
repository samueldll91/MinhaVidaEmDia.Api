namespace MinhaVidaEmDia.Api.Dtos.Catalogo;

public record SituacaoResumoResponse(
    string Slug, string Nome, string Descricao, string Icone, int? TempoEstimadoDias, bool Recorrente);

public record CategoriaResponse(
    int Id, string Nome, string Icone, List<SituacaoResumoResponse> Situacoes);

public record SituacaoDetalheResponse(
    string Slug, string Nome, string Descricao, string Icone, string Categoria,
    int? TempoEstimadoDias, bool Recorrente, List<string> EtapasPrevistas);

public record OpcaoResponse(string Valor, string Rotulo);

public record PerguntaResponse(
    string Chave, string Texto, string? Explicacao, string Tipo, bool Obrigatoria,
    int? Minimo, int? Maximo, List<OpcaoResponse> Opcoes);
