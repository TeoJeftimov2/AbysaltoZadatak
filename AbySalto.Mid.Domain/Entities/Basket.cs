using AbySalto.Mid.Domain.Exceptions;

namespace AbySalto.Mid.Domain.Entities;

/// <summary>
/// A user's shopping basket. Each user has at most one basket.
/// </summary>
public class Basket
{
    /// <summary>Upper bound on the quantity of a single product in the basket.</summary>
    public const int MaxQuantityPerItem = 100;

    private readonly List<BasketItem> _items = new();

    public int Id { get; private set; }
    public int UserId { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public IReadOnlyCollection<BasketItem> Items => _items.AsReadOnly();

    private Basket() { } // EF Core

    public Basket(int userId)
    {
        UserId = userId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Adds a product to the basket, or increases its quantity if it is already there.
    /// </summary>
    public void AddItem(int productId, int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        var existing = _items.FirstOrDefault(i => i.ProductId == productId);
        if ((long)(existing?.Quantity ?? 0) + quantity > MaxQuantityPerItem)
            throw new DomainException($"A basket can hold at most {MaxQuantityPerItem} units of one product.");

        if (existing is null)
            _items.Add(new BasketItem(productId, quantity));
        else
            existing.IncreaseQuantity(quantity);

        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Removes a product from the basket. With a quantity, only that many units are removed;
    /// the item is dropped once its quantity reaches zero. Returns false if the product is not in the basket.
    /// </summary>
    public bool RemoveItem(int productId, int? quantity = null)
    {
        if (quantity is <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        var existing = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is null)
            return false;

        if (quantity is null || quantity >= existing.Quantity)
            _items.Remove(existing);
        else
            existing.DecreaseQuantity(quantity.Value);

        UpdatedAt = DateTime.UtcNow;
        return true;
    }
}
