using System.ComponentModel.DataAnnotations;

namespace ClinicaAPI.DTOs;

public class CreateProntuarioDto
{
    public Guid? AgendamentoId { get; set; }

    [Required(ErrorMessage = "Tipo de registro é obrigatório")]
    public string TipoRegistro { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descrição é obrigatória")]
    public string Descricao { get; set; } = string.Empty;

    public string? Diagnostico { get; set; }
    public string? Medicamentos { get; set; }
    public string? Observacoes { get; set; }
    public string? ResultadoExame { get; set; }
    public string? AnexoUrl { get; set; }
}

public class ProntuarioResponseDto
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public Guid? AgendamentoId { get; set; }
    public string TipoRegistro { get; set; } = string.Empty;
    public DateTime DataRegistro { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public string? Diagnostico { get; set; }
    public string? Medicamentos { get; set; }
    public string? Observacoes { get; set; }
    public string? ResultadoExame { get; set; }
    public string? AnexoUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}
