using CyberNet.Application.DTOs;
using CyberNet.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CyberNet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NeuralLinksController : ControllerBase
    {
        private readonly INeuralLinkService _neuralLinkService;
        private readonly ILogger<NeuralLinksController> _logger;

        public NeuralLinksController(INeuralLinkService neuralLinkService, ILogger<NeuralLinksController> logger)
        {
            _neuralLinkService = neuralLinkService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var links = await _neuralLinkService.GetAllAsync();
                return Ok(links);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar todas as conexões neurais");
                return StatusCode(500, new { error = "Erro interno do servidor" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var link = await _neuralLinkService.GetByIdAsync(id);
                if (link == null)
                {
                    return NotFound(new { error = "Conexão neural não encontrada" });
                }

                return Ok(link);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar conexão neural {Id}", id);
                return StatusCode(500, new { error = "Erro interno do servidor" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateNeuralLinkDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Para simplificar, vamos usar um senderId fixo por enquanto
                // Na implementação real, isso viria do token de autenticação
                var senderId = Guid.NewGuid(); // Temporário

                var link = await _neuralLinkService.CreateAsync(createDto, senderId);
                return CreatedAtAction(nameof(GetById), new { id = link.Id }, link);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar conexão neural");
                return StatusCode(500, new { error = "Erro interno do servidor" });
            }
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateNeuralLinkStatusDto updateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var link = await _neuralLinkService.UpdateStatusAsync(id, updateDto);
                if (link == null)
                {
                    return NotFound(new { error = "Conexão neural não encontrada" });
                }

                return Ok(link);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar status da conexão neural {Id}", id);
                return StatusCode(500, new { error = "Erro interno do servidor" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var success = await _neuralLinkService.DeleteAsync(id);
                if (!success)
                {
                    return NotFound(new { error = "Conexão neural não encontrada" });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao deletar conexão neural {Id}", id);
                return StatusCode(500, new { error = "Erro interno do servidor" });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(Guid userId)
        {
            try
            {
                var links = await _neuralLinkService.GetByUserIdAsync(userId);
                return Ok(links);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar conexões neurais do usuário {UserId}", userId);
                return StatusCode(500, new { error = "Erro interno do servidor" });
            }
        }

        [HttpGet("connections/{userId}")]
        public async Task<IActionResult> GetConnections(Guid userId)
        {
            try
            {
                var connections = await _neuralLinkService.GetConnectionsAsync(userId);
                return Ok(connections);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar conexões do usuário {UserId}", userId);
                return StatusCode(500, new { error = "Erro interno do servidor" });
            }
        }
    }
}
