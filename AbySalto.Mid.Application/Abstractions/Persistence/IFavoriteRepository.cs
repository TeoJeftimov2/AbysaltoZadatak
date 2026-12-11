using AbySalto.Mid.Domain.Entities;

namespace AbySalto.Mid.Application.Abstractions.Persistence;

public interface IFavoriteRepository
{
    Task<FavoriteProduct?> GetAsync(int userId, int productId, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int userId, int productId, CancellationToken cancellationToken = default);

    /// <summary>The user's favourites, newest first.</summary>
    Task<IReadOnlyList<FavoriteProduct>> ListByUserAsync(int userId, CancellationToken cancellationToken = default);

    void Add(FavoriteProduct favorite);

    void Remove(FavoriteProduct favorite);
}
