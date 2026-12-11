using AbySalto.Mid.Application.Abstractions.Catalog;
using AbySalto.Mid.Application.Abstractions.Persistence;
using AbySalto.Mid.Application.Abstractions.Security;
using AbySalto.Mid.Application.Baskets.Dtos;
using AbySalto.Mid.Application.Exceptions;
using AbySalto.Mid.Domain.Entities;

namespace AbySalto.Mid.Application.Baskets;

public class BasketService(
    IBasketRepository baskets,
    IProductCatalog catalog,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser) : IBasketService
{
    public async Task<BasketDto> GetAsync(CancellationToken cancellationToken = default)
    {
        // Reading doesn't create a basket; a user without one simply has an empty basket.
        var basket = await baskets.GetByUserAsync(currentUser.UserId, cancellationToken);
        return await ToDtoAsync(basket, cancellationToken);
    }

    public async Task<BasketDto> AddItemAsync(AddBasketItemRequest request, CancellationToken cancellationToken = default)
    {
        // Throws NotFoundException for an unknown product.
        await catalog.GetProductAsync(request.ProductId, cancellationToken);

        var userId = currentUser.UserId;
        var basket = await baskets.GetByUserAsync(userId, cancellationToken);
        if (basket is null)
        {
            basket = new Basket(userId);
            baskets.Add(basket);
        }

        basket.AddItem(request.ProductId, request.Quantity);
        await SaveAsync(cancellationToken);

        return await ToDtoAsync(basket, cancellationToken);
    }

    public async Task<BasketDto> RemoveItemAsync(int productId, int? quantity, CancellationToken cancellationToken = default)
    {
        var basket = await baskets.GetByUserAsync(currentUser.UserId, cancellationToken);
        if (basket is null || !basket.RemoveItem(productId, quantity))
            throw new NotFoundException($"Product {productId} is not in your basket.");

        await SaveAsync(cancellationToken);

        return await ToDtoAsync(basket, cancellationToken);
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConflictException ex)
        {
            // Two requests for the same user created the basket, or the same line, at the same time.
            throw new ConflictException("Your basket was changed by another request. Please try again.", ex);
        }
    }

    private async Task<BasketDto> ToDtoAsync(Basket? basket, CancellationToken cancellationToken)
    {
        if (basket is null || basket.Items.Count == 0)
            return BasketDto.Empty;

        var items = basket.Items.OrderBy(i => i.Id).ToList();
        var products = await catalog.GetProductsByIdsAsync(items.Select(i => i.ProductId), cancellationToken);

        var lines = items
            .Select(i => products.TryGetValue(i.ProductId, out var p)
                ? new BasketLineDto(i.ProductId, p.Title, p.Thumbnail, p.Price, i.Quantity, p.Price * i.Quantity, true)
                : new BasketLineDto(i.ProductId, null, null, null, i.Quantity, null, false))
            .ToList();

        return new BasketDto(
            lines,
            lines.Sum(l => l.Quantity),
            lines.Sum(l => l.LineTotal ?? 0m));
    }
}
