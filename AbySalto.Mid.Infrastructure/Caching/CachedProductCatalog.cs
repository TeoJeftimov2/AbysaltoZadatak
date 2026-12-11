using System.Globalization;
using AbySalto.Mid.Application.Abstractions.Catalog;
using AbySalto.Mid.Application.Exceptions;
using AbySalto.Mid.Application.Products.Dtos;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AbySalto.Mid.Infrastructure.Caching;

/// <summary>
/// Caching decorator for <see cref="IProductCatalog"/>, so repeated reads don't call DummyJSON. HybridCache also
/// collapses concurrent misses for the same key into a single call.
/// </summary>
internal sealed class CachedProductCatalog(
    IProductCatalog inner,
    HybridCache cache,
    IOptions<ProductCacheOptions> options,
    ILogger<CachedProductCatalog> logger) : IProductCatalog
{
    private readonly HybridCacheEntryOptions _entryOptions = new()
    {
        Expiration = TimeSpan.FromMinutes(options.Value.ExpirationMinutes),
        LocalCacheExpiration = TimeSpan.FromMinutes(options.Value.ExpirationMinutes),
    };

    public async Task<CatalogPage> GetProductsAsync(CatalogQuery query, CancellationToken cancellationToken = default)
    {
        var key = string.Create(CultureInfo.InvariantCulture,
            $"products:list:skip={query.Skip}:limit={query.Limit}:sort={query.SortBy ?? "-"}:{query.Order}");

        var fetched = false;
        var page = await cache.GetOrCreateAsync(
            key,
            async ct =>
            {
                fetched = true;
                logger.LogInformation("Product cache miss for {CacheKey}; calling DummyJSON", key);
                return await inner.GetProductsAsync(query, ct);
            },
            _entryOptions,
            cancellationToken: cancellationToken);

        // A freshly fetched list already holds full product details: store them per product as well, so later
        // lookups by id (product details, favourites, basket) don't call DummyJSON again.
        if (fetched)
        {
            foreach (var product in page.Items)
                await cache.SetAsync(ProductKey(product.Id), product, _entryOptions, cancellationToken: cancellationToken);
        }

        return page;
    }

    public async Task<ProductDto> GetProductAsync(int id, CancellationToken cancellationToken = default)
    {
        var key = ProductKey(id);

        // Unknown ids are cached too (as null), so repeated requests for them don't reach DummyJSON either.
        var product = await cache.GetOrCreateAsync<ProductDto?>(
            key,
            async ct =>
            {
                logger.LogInformation("Product cache miss for {CacheKey}; calling DummyJSON", key);
                try
                {
                    return await inner.GetProductAsync(id, ct);
                }
                catch (NotFoundException)
                {
                    return null;
                }
            },
            _entryOptions,
            cancellationToken: cancellationToken);

        return product ?? throw new NotFoundException($"Product {id} was not found.");
    }

    private static string ProductKey(int id) => string.Create(CultureInfo.InvariantCulture, $"products:id={id}");
}
