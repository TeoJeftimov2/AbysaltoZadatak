using AbySalto.Mid.Application.Abstractions.Catalog;
using AbySalto.Mid.Application.Abstractions.Persistence;
using AbySalto.Mid.Application.Abstractions.Security;
using AbySalto.Mid.Application.Exceptions;
using AbySalto.Mid.Application.Favorites.Dtos;
using AbySalto.Mid.Domain.Entities;

namespace AbySalto.Mid.Application.Favorites;

public class FavoriteService(
    IFavoriteRepository favorites,
    IProductCatalog catalog,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IFavoriteService
{
    public async Task AddAsync(int productId, CancellationToken cancellationToken = default)
    {
        var userId = currentUser.UserId;

        if (await favorites.ExistsAsync(userId, productId, cancellationToken))
            return;

        // Throws NotFoundException for an unknown product.
        await catalog.GetProductAsync(productId, cancellationToken);

        favorites.Add(new FavoriteProduct(userId, productId));
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConflictException)
        {
            // A concurrent request added the same favourite between our check and the insert: same end state.
        }
    }

    public async Task RemoveAsync(int productId, CancellationToken cancellationToken = default)
    {
        var favorite = await favorites.GetAsync(currentUser.UserId, productId, cancellationToken)
            ?? throw new NotFoundException($"Product {productId} is not in your favourites.");

        favorites.Remove(favorite);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FavoriteProductDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var list = await favorites.ListByUserAsync(currentUser.UserId, cancellationToken);
        var products = await catalog.GetProductsByIdsAsync(list.Select(f => f.ProductId), cancellationToken);

        // A product removed from the catalog since it was favourited is kept, without details.
        return list
            .Select(f => new FavoriteProductDto(f.ProductId, f.AddedAt, products.GetValueOrDefault(f.ProductId)))
            .ToList();
    }
}
