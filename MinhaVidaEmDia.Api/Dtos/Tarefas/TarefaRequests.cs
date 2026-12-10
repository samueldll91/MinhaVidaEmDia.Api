using System.ComponentModel.DataAnnotations;

namespace MinhaVidaEmDia.Api.Dtos.Tarefas;

public class AtualizarTarefaRequest
{
    [Required(ErrorMessage = "Informe o título da tarefa.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "O título deve ter entre 2 e 200 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "A descrição pode ter no máximo 1000 caracteres.")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "Informe a prioridade.")]
    [StringLength(10)]
    public string Prioridade { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a data de vencimento.")]
    public DateOnly? DataVencimento { get; set; }
}
