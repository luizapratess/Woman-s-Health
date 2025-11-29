using ClinicaAPI.DTOs;
using ClinicaAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProntuariosController : ControllerBase
{
    private readonly ProntuarioService _prontuarioService;
    private readonly TokenService _tokenService;

    public ProntuariosController(ProntuarioService prontuarioService, TokenService tokenService)
    {
        _prontuarioService = prontuarioService;
        _tokenService = tokenService;
    }

    [HttpPost]
    public async Task<ActionResult<ProntuarioResponseDto>> Create([FromBody] CreateProntuarioDto dto)
    {
        try
        {
            var clienteId = _tokenService.GetClienteIdFromToken(User);
            if (clienteId == null)
                return Unauthorized(new { message = "Token inválido" });

            var response = await _prontuarioService.CreateAsync(Guid.Parse(clienteId), dto);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao criar registro no prontuário", error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<ProntuarioResponseDto>>> GetAll()
    {
        try
        {
            var clienteId = _tokenService.GetClienteIdFromToken(User);
            if (clienteId == null)
                return Unauthorized(new { message = "Token inválido" });

            var prontuarios = await _prontuarioService.GetByClienteIdAsync(Guid.Parse(clienteId));
            return Ok(prontuarios);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao buscar prontuários", error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProntuarioResponseDto>> GetById(Guid id)
    {
        try
        {
            var clienteId = _tokenService.GetClienteIdFromToken(User);
            if (clienteId == null)
                return Unauthorized(new { message = "Token inválido" });

            var prontuario = await _prontuarioService.GetByIdAsync(id, Guid.Parse(clienteId));
            if (prontuario == null)
                return NotFound(new { message = "Registro não encontrado" });

            return Ok(prontuario);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao buscar prontuário", error = ex.Message });
        }
    }

    [HttpGet("agendamento/{agendamentoId}")]
    public async Task<ActionResult<List<ProntuarioResponseDto>>> GetByAgendamento(Guid agendamentoId)
    {
        try
        {
            var clienteId = _tokenService.GetClienteIdFromToken(User);
            if (clienteId == null)
                return Unauthorized(new { message = "Token inválido" });

            var prontuarios = await _prontuarioService.GetByAgendamentoIdAsync(agendamentoId, Guid.Parse(clienteId));
            return Ok(prontuarios);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Erro ao buscar prontuários", error = ex.Message });
        }
    }
}
