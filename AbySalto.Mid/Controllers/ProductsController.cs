using AbySalto.Mid.Application.Common;
using AbySalto.Mid.Application.Products;
using AbySalto.Mid.Application.Products.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace AbySalto.Mid.Controllers
{
    [ApiController]
    [Route("api/products")]
    [Produces("application/json")]
    public class ProductsController(IProductService productService) : ControllerBase
    {
        /// <summary>Lists products from the catalog, paged and optionally sorted.</summary>
        [HttpGet]
        [ProducesResponseType<PagedResult<ProductDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<PagedResult<ProductDto>>> GetProducts(
            [FromQuery] ProductListRequest request, CancellationToken cancellationToken)
        {
            return Ok(await productService.GetProductsAsync(request, cancellationToken));
        }

        /// <summary>Returns a single product.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType<ProductDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<ProductDto>> GetProduct(int id, CancellationToken cancellationToken)
        {
            return Ok(await productService.GetProductAsync(id, cancellationToken));
        }
    }
}
