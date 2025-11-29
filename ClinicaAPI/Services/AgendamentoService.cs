using ClinicaAPI.DTOs;
using ClinicaAPI.Models;

namespace ClinicaAPI.Services;

public class AgendamentoService
{
    private readonly SupabaseService _supabaseService;

    public AgendamentoService(SupabaseService supabaseService)
    {
        _supabaseService = supabaseService;
    }

    public async Task<AgendamentoResponseDto> CreateAsync(Guid clienteId, CreateAgendamentoDto dto)
    {
        var agendamento = new Agendamento
        {
            Id = Guid.NewGuid(),
            ClienteId = clienteId,
            TipoExame = dto.TipoExame,
            DataHora = dto.DataHora,
            Status = "Agendado",
            Observacoes = dto.Observacoes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var response = await _supabaseService.Client
            .From<Agendamento>()
            .Insert(agendamento);

        var created = response.Models.FirstOrDefault();
        if (created == null)
        {
            throw new InvalidOperationException("Erro ao criar agendamento");
        }

        // Buscar cliente para retornar nome
        var cliente = await _supabaseService.Client
            .From<Cliente>()
            .Where(c => c.Id == clienteId)
            .Single();

        return new AgendamentoResponseDto
        {
            Id = created.Id,
            ClienteId = created.ClienteId,
            ClienteNome = cliente?.Nome ?? "",
            TipoExame = created.TipoExame,
            DataHora = created.DataHora,
            Status = created.Status,
            Observacoes = created.Observacoes,
            CreatedAt = created.CreatedAt
        };
    }

    public async Task<List<AgendamentoResponseDto>> GetByClienteIdAsync(Guid clienteId)
    {
        var agendamentos = await _supabaseService.Client
            .From<Agendamento>()
            .Where(a => a.ClienteId == clienteId)
            .Order(a => a.DataHora, Postgrest.Constants.Ordering.Descending)
            .Get();

        var cliente = await _supabaseService.Client
            .From<Cliente>()
            .Where(c => c.Id == clienteId)
            .Single();

        return agendamentos.Models.Select(a => new AgendamentoResponseDto
        {
            Id = a.Id,
            ClienteId = a.ClienteId,
            ClienteNome = cliente?.Nome ?? "",
            TipoExame = a.TipoExame,
            DataHora = a.DataHora,
            Status = a.Status,
            Observacoes = a.Observacoes,
            CreatedAt = a.CreatedAt
        }).ToList();
    }

    public async Task<AgendamentoResponseDto?> GetByIdAsync(Guid id, Guid clienteId)
    {
        var agendamento = await _supabaseService.Client
            .From<Agendamento>()
            .Where(a => a.Id == id && a.ClienteId == clienteId)
            .Single();

        if (agendamento == null) return null;

        var cliente = await _supabaseService.Client
            .From<Cliente>()
            .Where(c => c.Id == clienteId)
            .Single();

        return new AgendamentoResponseDto
        {
            Id = agendamento.Id,
            ClienteId = agendamento.ClienteId,
            ClienteNome = cliente?.Nome ?? "",
            TipoExame = agendamento.TipoExame,
            DataHora = agendamento.DataHora,
            Status = agendamento.Status,
            Observacoes = agendamento.Observacoes,
            CreatedAt = agendamento.CreatedAt
        };
    }

    public async Task<AgendamentoResponseDto?> UpdateAsync(Guid id, Guid clienteId, UpdateAgendamentoDto dto)
    {
        var agendamento = await _supabaseService.Client
            .From<Agendamento>()
            .Where(a => a.Id == id && a.ClienteId == clienteId)
            .Single();

        if (agendamento == null) return null;

        if (dto.DataHora.HasValue)
            agendamento.DataHora = dto.DataHora.Value;

        if (!string.IsNullOrEmpty(dto.Status))
            agendamento.Status = dto.Status;

        if (dto.Observacoes != null)
            agendamento.Observacoes = dto.Observacoes;

        agendamento.UpdatedAt = DateTime.UtcNow;

        var response = await _supabaseService.Client
            .From<Agendamento>()
            .Update(agendamento);

        var updated = response.Models.FirstOrDefault();
        if (updated == null) return null;

        var cliente = await _supabaseService.Client
            .From<Cliente>()
            .Where(c => c.Id == clienteId)
            .Single();

        return new AgendamentoResponseDto
        {
            Id = updated.Id,
            ClienteId = updated.ClienteId,
            ClienteNome = cliente?.Nome ?? "",
            TipoExame = updated.TipoExame,
            DataHora = updated.DataHora,
            Status = updated.Status,
            Observacoes = updated.Observacoes,
            CreatedAt = updated.CreatedAt
        };
    }

    public async Task<bool> CancelAsync(Guid id, Guid clienteId)
    {
        var agendamento = await _supabaseService.Client
            .From<Agendamento>()
            .Where(a => a.Id == id && a.ClienteId == clienteId)
            .Single();

        if (agendamento == null) return false;

        agendamento.Status = "Cancelado";
        agendamento.UpdatedAt = DateTime.UtcNow;

        await _supabaseService.Client
            .From<Agendamento>()
            .Update(agendamento);

        return true;
    }
}
