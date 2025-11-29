using ClinicaAPI.DTOs;
using ClinicaAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AgendamentosController : ControllerBase
{
    private readonly AgendamentoService _agendamentoService;
    private readonly TokenService _tokenService;

    public AgendamentosController(AgendamentoService agendamentoService, TokenService tokenService)
    {
        _agendamentoService = agendamentoService;
        _tokenService = tokenService;
    }

    [HttpPost]
    public async Task<ActionResult<AgendamentoResponseDto>> Create([FromBody] CreateAgendamentoDto dto)
    {
        try
        {
            var clienteId = _tokenService.GetClienteIdFromToken(User);
            if (clienteId == null)
                return Unauthorized(new { message = "Token inválido" });

            var response = await _agendamentoService.CreateAsync(Guid.Parse(clienteId), dto);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao criar agendamento", error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<AgendamentoResponseDto>>> GetAll()
    {
        try
        {
            var clienteId = _tokenService.GetClienteIdFromToken(User);
            if (clienteId == null)
                return Unauthorized(new { message = "Token inválido" });

            var agendamentos = await _agendamentoService.GetByClienteIdAsync(Guid.Parse(clienteId));
            return Ok(agendamentos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao buscar agendamentos", error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AgendamentoResponseDto>> GetById(Guid id)
    {
        try
        {
            var clienteId = _tokenService.GetClienteIdFromToken(User);
            if (clienteId == null)
                return Unauthorized(new { message = "Token inválido" });

            var agendamento = await _agendamentoService.GetByIdAsync(id, Guid.Parse(clienteId));
            if (agendamento == null)
                return NotFound(new { message = "Agendamento não encontrado" });

            return Ok(agendamento);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao buscar agendamento", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AgendamentoResponseDto>> Update(Guid id, [FromBody] UpdateAgendamentoDto dto)
    {
        try
        {
            var clienteId = _tokenService.GetClienteIdFromToken(User);
            if (clienteId == null)
                return Unauthorized(new { message = "Token inválido" });

            var updated = await _agendamentoService.UpdateAsync(id, Guid.Parse(clienteId), dto);
            if (updated == null)
                return NotFound(new { message = "Agendamento não encontrado" });

            return Ok(updated);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao atualizar agendamento", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Cancel(Guid id)
    {
        try
        {
            var clienteId = _tokenService.GetClienteIdFromToken(User);
            if (clienteId == null)
                return Unauthorized(new { message = "Token inválido" });

            var canceled = await _agendamentoService.CancelAsync(id, Guid.Parse(clienteId));
            if (!canceled)
                return NotFound(new { message = "Agendamento não encontrado" });

            return Ok(new { message = "Agendamento cancelado com sucesso" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao cancelar agendamento", error = ex.Message });
        }
    }
}
