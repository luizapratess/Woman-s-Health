using ClinicaAPI.DTOs;
using ClinicaAPI.Models;
using Postgrest;
using Supabase;

namespace ClinicaAPI.Services;

public class AuthService
{
    private readonly SupabaseService _supabaseService;
    private readonly TokenService _tokenService;

    public AuthService(SupabaseService supabaseService, TokenService tokenService)
    {
        _supabaseService = supabaseService;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        // Verificar se o email já existe
        var existingCliente = await _supabaseService.Client
            .From<Cliente>()
            .Where(c => c.Email == registerDto.Email)
            .Single();

        if (existingCliente != null)
        {
            throw new InvalidOperationException("Email já cadastrado");
        }

        // Criar novo cliente
        var cliente = new Cliente
        {
            Id = Guid.NewGuid(),
            Nome = registerDto.Nome,
            Email = registerDto.Email,
            Cpf = registerDto.Cpf,
            Telefone = registerDto.Telefone,
            DataNascimento = registerDto.DataNascimento,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var response = await _supabaseService.Client
            .From<Cliente>()
            .Insert(cliente);

        var createdCliente = response.Models.FirstOrDefault();
        if (createdCliente == null)
        {
            throw new InvalidOperationException("Erro ao criar cliente");
        }

        var token = _tokenService.GenerateToken(createdCliente.Id.ToString(), createdCliente.Email);

        return new AuthResponseDto
        {
            ClienteId = createdCliente.Id,
            Nome = createdCliente.Nome,
            Email = createdCliente.Email,
            Token = token
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        var cliente = await _supabaseService.Client
            .From<Cliente>()
            .Where(c => c.Email == loginDto.Email)
            .Single();

        if (cliente == null)
        {
            throw new UnauthorizedAccessException("Credenciais inválidas");
        }

        if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, cliente.PasswordHash))
        {
            throw new UnauthorizedAccessException("Credenciais inválidas");
        }

        var token = _tokenService.GenerateToken(cliente.Id.ToString(), cliente.Email);

        return new AuthResponseDto
        {
            ClienteId = cliente.Id,
            Nome = cliente.Nome,
            Email = cliente.Email,
            Token = token
        };
    }
}
