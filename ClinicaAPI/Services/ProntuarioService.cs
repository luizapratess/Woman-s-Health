using ClinicaAPI.DTOs;
using ClinicaAPI.Models;

namespace ClinicaAPI.Services;

public class ProntuarioService
{
    private readonly SupabaseService _supabaseService;

    public ProntuarioService(SupabaseService supabaseService)
    {
        _supabaseService = supabaseService;
    }

    public async Task<ProntuarioResponseDto> CreateAsync(Guid clienteId, CreateProntuarioDto dto)
    {
        var prontuario = new Prontuario
        {
            Id = Guid.NewGuid(),
            ClienteId = clienteId,
            AgendamentoId = dto.AgendamentoId,
            TipoRegistro = dto.TipoRegistro,
            DataRegistro = DateTime.UtcNow,
            Descricao = dto.Descricao,
            Diagnostico = dto.Diagnostico,
            Medicamentos = dto.Medicamentos,
            Observacoes = dto.Observacoes,
            ResultadoExame = dto.ResultadoExame,
            AnexoUrl = dto.AnexoUrl,
            CreatedAt = DateTime.UtcNow
        };

        var response = await _supabaseService.Client
            .From<Prontuario>()
            .Insert(prontuario);

        var created = response.Models.FirstOrDefault();
        if (created == null)
        {
            throw new InvalidOperationException("Erro ao criar registro no prontuário");
        }

        return MapToDto(created);
    }

    public async Task<List<ProntuarioResponseDto>> GetByClienteIdAsync(Guid clienteId)
    {
        var prontuarios = await _supabaseService.Client
            .From<Prontuario>()
            .Where(p => p.ClienteId == clienteId)
            .Order(p => p.DataRegistro, Postgrest.Constants.Ordering.Descending)
            .Get();

        return prontuarios.Models.Select(MapToDto).ToList();
    }

    public async Task<ProntuarioResponseDto?> GetByIdAsync(Guid id, Guid clienteId)
    {
        var prontuario = await _supabaseService.Client
            .From<Prontuario>()
            .Where(p => p.Id == id && p.ClienteId == clienteId)
            .Single();

        return prontuario == null ? null : MapToDto(prontuario);
    }

    public async Task<List<ProntuarioResponseDto>> GetByAgendamentoIdAsync(Guid agendamentoId, Guid clienteId)
    {
        var prontuarios = await _supabaseService.Client
            .From<Prontuario>()
            .Where(p => p.AgendamentoId == agendamentoId && p.ClienteId == clienteId)
            .Get();

        return prontuarios.Models.Select(MapToDto).ToList();
    }

    private static ProntuarioResponseDto MapToDto(Prontuario prontuario)
    {
        return new ProntuarioResponseDto
        {
            Id = prontuario.Id,
            ClienteId = prontuario.ClienteId,
            AgendamentoId = prontuario.AgendamentoId,
            TipoRegistro = prontuario.TipoRegistro,
            DataRegistro = prontuario.DataRegistro,
            Descricao = prontuario.Descricao,
            Diagnostico = prontuario.Diagnostico,
            Medicamentos = prontuario.Medicamentos,
            Observacoes = prontuario.Observacoes,
            ResultadoExame = prontuario.ResultadoExame,
            AnexoUrl = prontuario.AnexoUrl,
            CreatedAt = prontuario.CreatedAt
        };
    }
}
