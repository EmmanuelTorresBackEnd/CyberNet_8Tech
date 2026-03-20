using CyberNet.Application.DTOs;
using CyberNet.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CyberNet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IdentitiesController : ControllerBase
    {
        private readonly IIdentityService _identityService;
        private readonly ILogger<IdentitiesController> _logger;

        public IdentitiesController(IIdentityService identityService, ILogger<IdentitiesController> logger)
        {
            _identityService = identityService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var identities = await _identityService.GetAllAsync();
                return Ok(identities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar todas as identidades");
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
    }
}
