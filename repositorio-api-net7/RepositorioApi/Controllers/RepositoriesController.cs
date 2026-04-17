using Microsoft.AspNetCore.Mvc;
using RepositorioApi.Application.Interfaces;

namespace RepositorioApi.Controllers
{
    [ApiController]
    [Route("api/repositories")]
    public class RepositoriesController : ControllerBase
    {
        private readonly IRepositoryService _repositoryService;

        public RepositoriesController(IRepositoryService repositoryService)
        {
            _repositoryService = repositoryService;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name, CancellationToken cancellationToken)
        {
            var result = await _repositoryService.SearchRepositoriesAsync(name, cancellationToken);
            return Ok(result);
        }

        [HttpGet("relevant")]
        public async Task<IActionResult> GetRelevant([FromQuery] string name, CancellationToken cancellationToken)
        {
            var result = await _repositoryService.GetRelevantRepositoriesAsync(name, cancellationToken);
            return Ok(result);
        }
    }
}
