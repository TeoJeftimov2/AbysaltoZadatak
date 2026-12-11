using AbySalto.Mid.Application.Favorites;
using AbySalto.Mid.Application.Favorites.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AbySalto.Mid.Controllers
{
    /// <summary>The current user's favourite products. Lives under api/products alongside the catalog.</summary>
    [ApiController]
    [Route("api/products")]
    [Authorize]
    [Produces("application/json")]
    public class FavoritesController(IFavoriteService favoriteService) : ControllerBase
    {
        /// <summary>Lists the current user's favourite products, newest first, with catalog details.</summary>
        [HttpGet("favorites")]
        [ProducesResponseType<IReadOnlyList<FavoriteProductDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<IReadOnlyList<FavoriteProductDto>>> GetFavorites(CancellationToken cancellationToken)
        {
            return Ok(await favoriteService.ListAsync(cancellationToken));
        }

        /// <summary>Adds a product to the current user's favourites. Adding an existing favourite is a no-op.</summary>
        [HttpPost("{id:int}/favorite")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> AddFavorite(int id, CancellationToken cancellationToken)
        {
            await favoriteService.AddAsync(id, cancellationToken);
            return NoContent();
        }

        /// <summary>Removes a product from the current user's favourites.</summary>
        [HttpDelete("{id:int}/favorite")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveFavorite(int id, CancellationToken cancellationToken)
        {
            await favoriteService.RemoveAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
