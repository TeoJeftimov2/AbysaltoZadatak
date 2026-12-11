using System.ComponentModel.DataAnnotations;
using AbySalto.Mid.Application.Baskets;
using AbySalto.Mid.Application.Baskets.Dtos;
using AbySalto.Mid.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AbySalto.Mid.Controllers
{
    /// <summary>The current user's basket.</summary>
    [ApiController]
    [Route("api/basket")]
    [Authorize]
    [Produces("application/json")]
    public class BasketController(IBasketService basketService) : ControllerBase
    {
        /// <summary>Returns the current user's basket with product details and totals.</summary>
        [HttpGet]
        [ProducesResponseType<BasketDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<BasketDto>> GetBasket(CancellationToken cancellationToken)
        {
            return Ok(await basketService.GetAsync(cancellationToken));
        }

        /// <summary>
        /// Adds a product to the basket, or increases its quantity if it's already there. Returns the updated basket.
        /// </summary>
        [HttpPost("items")]
        [ProducesResponseType<BasketDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<BasketDto>> AddBasketItem(AddBasketItemRequest request, CancellationToken cancellationToken)
        {
            return Ok(await basketService.AddItemAsync(request, cancellationToken));
        }

        /// <summary>
        /// Removes a product from the basket. With <paramref name="quantity"/>, removes only that many units (the
        /// line is dropped when none are left). Returns the updated basket.
        /// </summary>
        [HttpDelete("items/{productId:int}")]
        [ProducesResponseType<BasketDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<BasketDto>> RemoveBasketItem(
            int productId,
            [FromQuery, Range(1, Basket.MaxQuantityPerItem)] int? quantity,
            CancellationToken cancellationToken)
        {
            return Ok(await basketService.RemoveItemAsync(productId, quantity, cancellationToken));
        }
    }
}
