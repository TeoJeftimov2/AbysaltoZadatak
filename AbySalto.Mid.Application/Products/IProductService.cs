using AbySalto.Mid.Application.Common;
using AbySalto.Mid.Application.Products.Dtos;

namespace AbySalto.Mid.Application.Products;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(ProductListRequest request, CancellationToken cancellationToken = default);

    Task<ProductDto> GetProductAsync(int id, CancellationToken cancellationToken = default);
}
