using AbySalto.Mid.Domain.Entities;

namespace AbySalto.Mid.Application.Abstractions.Persistence;

public interface IBasketRepository
{
    /// <summary>The user's basket with its items (tracked), or null if the user has none yet.</summary>
    Task<Basket?> GetByUserAsync(int userId, CancellationToken cancellationToken = default);

    void Add(Basket basket);
}
