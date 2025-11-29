using Postgrest.Attributes;
using Postgrest.Models;

namespace ClinicaAPI.Models;

[Table("prontuarios")]
public class Prontuario : BaseModel
{
    [PrimaryKey("id")]
    public Guid Id { get; set; }

    [Column("cliente_id")]
    public Guid ClienteId { get; set; }

    [Column("agendamento_id")]
    public Guid? AgendamentoId { get; set; }

    [Column("tipo_registro")]
    public string TipoRegistro { get; set; } = string.Empty;

    [Column("data_registro")]
    public DateTime DataRegistro { get; set; }

    [Column("descricao")]
    public string Descricao { get; set; } = string.Empty;

    [Column("diagnostico")]
    public string? Diagnostico { get; set; }

    [Column("medicamentos")]
    public string? Medicamentos { get; set; }

    [Column("observacoes")]
    public string? Observacoes { get; set; }

    [Column("resultado_exame")]
    public string? ResultadoExame { get; set; }

    [Column("anexo_url")]
    public string? AnexoUrl { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}
