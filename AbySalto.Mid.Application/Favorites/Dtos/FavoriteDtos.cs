using AbySalto.Mid.Application.Products.Dtos;

namespace AbySalto.Mid.Application.Favorites.Dtos;

/// <summary>
/// A favourite with its catalog details. <see cref="Product"/> is null if the product no longer exists in the
/// catalog.
/// </summary>
public record FavoriteProductDto(int ProductId, DateTime AddedAt, ProductDto? Product);
