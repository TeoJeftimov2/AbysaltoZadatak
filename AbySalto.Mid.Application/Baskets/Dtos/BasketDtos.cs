using System.ComponentModel.DataAnnotations;
using AbySalto.Mid.Domain.Entities;

namespace AbySalto.Mid.Application.Baskets.Dtos;

public record AddBasketItemRequest(int ProductId, [Range(1, Basket.MaxQuantityPerItem)] int Quantity = 1);

/// <summary>
/// A basket line. Title, Thumbnail, UnitPrice and LineTotal are null when the product no longer exists in the
/// catalog (<see cref="Available"/> is false); such lines don't count towards the basket total.
/// </summary>
public record BasketLineDto(
    int ProductId,
    string? Title,
    string? Thumbnail,
    decimal? UnitPrice,
    int Quantity,
    decimal? LineTotal,
    bool Available);

public record BasketDto(IReadOnlyList<BasketLineDto> Items, int TotalQuantity, decimal Total)
{
    public static readonly BasketDto Empty = new([], 0, 0m);
}
