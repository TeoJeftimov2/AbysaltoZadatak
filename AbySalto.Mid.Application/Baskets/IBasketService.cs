using AbySalto.Mid.Application.Baskets.Dtos;

namespace AbySalto.Mid.Application.Baskets;

/// <summary>The current user's basket.</summary>
public interface IBasketService
{
    Task<BasketDto> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Adds a product, or increases its quantity if it's already in the basket.</summary>
    Task<BasketDto> AddItemAsync(AddBasketItemRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a product, or only <paramref name="quantity"/> units of it. Throws
    /// <see cref="Exceptions.NotFoundException"/> if the product isn't in the basket.
    /// </summary>
    Task<BasketDto> RemoveItemAsync(int productId, int? quantity, CancellationToken cancellationToken = default);
}
