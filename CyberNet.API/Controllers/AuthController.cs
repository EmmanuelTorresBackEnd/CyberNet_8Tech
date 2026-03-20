using CyberNet.Application.DTOs;
using CyberNet.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CyberNet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IIdentityService _identityService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IIdentityService identityService, ILogger<AuthController> logger)
        {
            _identityService = identityService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Username))
                {
                    return BadRequest(new { error = "Username é obrigatório" });
                }

                // Simulação de login - na implementação real, verificar senha
                var identity = await _identityService.GetByUsernameAsync(request.Username);
                
                if (identity == null)
                {
                    return Unauthorized(new { error = "Usuário não encontrado" });
                }

                // Na implementação real, verificar hash da senha aqui
                // Por enquanto, aceitamos qualquer usuário existente

                return Ok(new LoginResponse
                {
                    Id = identity.Id,
                    Username = identity.Username,
                    DisplayName = identity.DisplayName,
                    Email = identity.Email,
                    Token = GenerateSimpleToken(identity.Username), // Token simples para demonstração
                    ExpiresAt = DateTime.UtcNow.AddHours(24)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro durante login do usuário {Username}", request.Username);
                return StatusCode(500, new { error = "Erro interno do servidor" });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Username) ||
                    string.IsNullOrWhiteSpace(request.Email) ||
                    string.IsNullOrWhiteSpace(request.DisplayName))
                {
                    return BadRequest(new { error = "Todos os campos são obrigatórios" });
                }

                // Verificar se usuário já existe
                var existingIdentity = await _identityService.GetByUsernameAsync(request.Username);
                if (existingIdentity != null)
                {
                    return Conflict(new { error = "Username já está em uso" });
                }

                // Criar nova identidade
                var createDto = new CreateIdentityDto
                {
                    Username = request.Username,
                    Email = request.Email,
                    DisplayName = request.DisplayName
                };

                var newIdentity = await _identityService.CreateAsync(createDto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newIdentity.Id },
                    new LoginResponse
                    {
                        Id = newIdentity.Id,
                        Username = newIdentity.Username,
                        DisplayName = newIdentity.DisplayName,
                        Email = newIdentity.Email,
                        Token = GenerateSimpleToken(newIdentity.Username),
                        ExpiresAt = DateTime.UtcNow.AddHours(24)
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro durante registro do usuário {Username}", request.Username);
                return StatusCode(500, new { error = "Erro interno do servidor" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var identity = await _identityService.GetByIdAsync(id);
                if (identity == null)
                {
                    return NotFound(new { error = "Identidade não encontrada" });
                }

                return Ok(identity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar identidade {Id}", id);
                return StatusCode(500, new { error = "Erro interno do servidor" });
            }
        }

        [HttpGet("username/{username}")]
        public async Task<IActionResult> GetByUsername(string username)
        {
            try
            {
                var identity = await _identityService.GetByUsernameAsync(username);
                if (identity == null)
                {
                    return NotFound(new { error = "Identidade não encontrada" });
                }

                return Ok(identity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar identidade {Username}", username);
                return StatusCode(500, new { error = "Erro interno do servidor" });
            }
        }

        private string GenerateSimpleToken(string username)
        {
            // Token JWT simples para demonstração
            // Na implementação real, usar biblioteca JWT proper
            var tokenData = $"{username}:{DateTime.UtcNow:yyyyMMddHHmmss}";
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(tokenData));
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class RegisterRequest
    {
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string? Bio { get; set; }
        public string? AvatarUrl { get; set; }
        public string Password { get; set; } = "";
    }

    public class LoginResponse
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Token { get; set; } = "";
        public DateTime ExpiresAt { get; set; }
    }
}
