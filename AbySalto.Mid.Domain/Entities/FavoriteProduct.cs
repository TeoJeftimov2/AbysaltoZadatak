namespace AbySalto.Mid.Domain.Entities;

/// <summary>
/// A product (identified by its DummyJSON id) that a user marked as favorite.
/// </summary>
public class FavoriteProduct
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public int ProductId { get; private set; }
    public DateTime AddedAt { get; private set; }

    private FavoriteProduct() { } // EF Core

    public FavoriteProduct(int userId, int productId)
    {
        UserId = userId;
        ProductId = productId;
        AddedAt = DateTime.UtcNow;
    }
}
