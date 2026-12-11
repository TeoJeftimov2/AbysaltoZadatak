using AbySalto.Mid.Domain.Exceptions;

namespace AbySalto.Mid.Domain.Entities;

/// <summary>
/// A line in a basket: a product (identified by its DummyJSON id) and a quantity.
/// </summary>
public class BasketItem
{
    public int Id { get; private set; }
    public int BasketId { get; private set; }
    public int ProductId { get; private set; }
    public int Quantity { get; private set; }

    private BasketItem() { } // EF Core

    internal BasketItem(int productId, int quantity)
    {
        ProductId = productId;
        Quantity = quantity;
    }

    internal void IncreaseQuantity(int amount) => Quantity += amount;

    internal void DecreaseQuantity(int amount)
    {
        if (amount >= Quantity)
            throw new DomainException("Cannot decrease quantity to zero or below; remove the item instead.");
        Quantity -= amount;
    }
}
