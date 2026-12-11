using AbySalto.Mid.Application.Favorites.Dtos;

namespace AbySalto.Mid.Application.Favorites;

/// <summary>Favourite products of the current user.</summary>
public interface IFavoriteService
{
    /// <summary>Marks a product as favourite. Idempotent: adding an existing favourite is not an error.</summary>
    Task AddAsync(int productId, CancellationToken cancellationToken = default);

    /// <summary>Removes a favourite; throws <see cref="Exceptions.NotFoundException"/> if it isn't one.</summary>
    Task RemoveAsync(int productId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FavoriteProductDto>> ListAsync(CancellationToken cancellationToken = default);
}
