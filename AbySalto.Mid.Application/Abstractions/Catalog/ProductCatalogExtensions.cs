using AbySalto.Mid.Application.Exceptions;
using AbySalto.Mid.Application.Products.Dtos;

namespace AbySalto.Mid.Application.Abstractions.Catalog;

public static class ProductCatalogExtensions
{
    // Cap on concurrent catalog lookups, to stay polite to the external API.
    private const int MaxConcurrentLookups = 4;

    /// <summary>
    /// Looks up several products concurrently. Products that no longer exist in the catalog are left out of the
    /// result; an unavailable catalog still throws <see cref="ExternalServiceException"/>.
    /// </summary>
    public static async Task<IReadOnlyDictionary<int, ProductDto>> GetProductsByIdsAsync(
        this IProductCatalog catalog, IEnumerable<int> productIds, CancellationToken cancellationToken = default)
    {
        var ids = productIds.Distinct().ToList();
        var found = new System.Collections.Concurrent.ConcurrentDictionary<int, ProductDto>();

        await Parallel.ForEachAsync(
            ids,
            new ParallelOptions { MaxDegreeOfParallelism = MaxConcurrentLookups, CancellationToken = cancellationToken },
            async (id, ct) =>
            {
                try
                {
                    found[id] = await catalog.GetProductAsync(id, ct);
                }
                catch (NotFoundException)
                {
                    // Removed from the catalog; the caller decides how to show it.
                }
            });

        return found;
    }
}
