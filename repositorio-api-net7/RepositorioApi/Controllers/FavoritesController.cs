using Microsoft.AspNetCore.Mvc;
using RepositorioApi.Application.DTOs;
using RepositorioApi.Application.Interfaces;

namespace RepositorioApi.Controllers
{
    [ApiController]
    [Route("api/favorites")]
    public class FavoritesController : ControllerBase
    {
        private readonly IRepositoryService _repositoryService;

        public FavoritesController(IRepositoryService repositoryService)
        {
            _repositoryService = repositoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var result = await _repositoryService.GetFavoritesAsync(cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] FavoriteRepositoryRequest request, CancellationToken cancellationToken)
        {
            await _repositoryService.AddFavoriteAsync(request, cancellationToken);
            return Ok();
        }

        [HttpDelete("{repositoryId:long}")]
        public async Task<IActionResult> Remove(long repositoryId, CancellationToken cancellationToken)
        {
            await _repositoryService.RemoveFavoriteAsync(repositoryId, cancellationToken);
            return NoContent();
        }
    }
}
