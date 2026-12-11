using AbySalto.Mid.Application.Products.Dtos;

namespace AbySalto.Mid.Application.Abstractions.Catalog;

/// <summary>
/// Read access to the external product catalog (DummyJSON). Implementations throw
/// <see cref="Exceptions.NotFoundException"/> for an unknown product and
/// <see cref="Exceptions.ExternalServiceException"/> when the catalog is unreachable or misbehaves.
/// </summary>
public interface IProductCatalog
{
    Task<CatalogPage> GetProductsAsync(CatalogQuery query, CancellationToken cancellationToken = default);

    Task<ProductDto> GetProductAsync(int id, CancellationToken cancellationToken = default);
}
