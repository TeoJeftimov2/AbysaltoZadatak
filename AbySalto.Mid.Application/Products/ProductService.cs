using AbySalto.Mid.Application.Abstractions.Catalog;
using AbySalto.Mid.Application.Common;
using AbySalto.Mid.Application.Products.Dtos;

namespace AbySalto.Mid.Application.Products;

public class ProductService(IProductCatalog catalog) : IProductService
{
    public async Task<PagedResult<ProductDto>> GetProductsAsync(
        ProductListRequest request, CancellationToken cancellationToken = default)
    {
        var sortBy = string.IsNullOrWhiteSpace(request.SortBy) ? null : request.SortBy.Trim().ToLowerInvariant();
        var query = new CatalogQuery(
            Skip: (request.Page - 1) * request.PageSize,
            Limit: request.PageSize,
            SortBy: sortBy,
            Order: request.Order);

        var page = await catalog.GetProductsAsync(query, cancellationToken);

        return new PagedResult<ProductDto>(page.Items, request.Page, request.PageSize, page.Total);
    }

    public Task<ProductDto> GetProductAsync(int id, CancellationToken cancellationToken = default) =>
        catalog.GetProductAsync(id, cancellationToken);
}
