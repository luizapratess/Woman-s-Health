using Postgrest.Attributes;
using Postgrest.Models;

namespace ClinicaAPI.Models;

[Table("agendamentos")]
public class Agendamento : BaseModel
{
    [PrimaryKey("id")]
    public Guid Id { get; set; }

    [Column("cliente_id")]
    public Guid ClienteId { get; set; }

    [Column("tipo_exame")]
    public string TipoExame { get; set; } = string.Empty;

    [Column("data_hora")]
    public DateTime DataHora { get; set; }

    [Column("status")]
    public string Status { get; set; } = "Agendado";

    [Column("observacoes")]
    public string? Observacoes { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }
}
