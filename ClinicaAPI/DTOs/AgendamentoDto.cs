using System.ComponentModel.DataAnnotations;

namespace ClinicaAPI.DTOs;

public class CreateAgendamentoDto
{
    [Required(ErrorMessage = "Tipo de exame é obrigatório")]
    public string TipoExame { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data e hora são obrigatórias")]
    public DateTime DataHora { get; set; }

    public string? Observacoes { get; set; }
}

public class UpdateAgendamentoDto
{
    public DateTime? DataHora { get; set; }
    public string? Status { get; set; }
    public string? Observacoes { get; set; }
}

public class AgendamentoResponseDto
{
    public Guid Id { get; set; }
    public Guid ClienteId { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public string TipoExame { get; set; } = string.Empty;
    public DateTime DataHora { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Observacoes { get; set; }
    public DateTime CreatedAt { get; set; }
}
