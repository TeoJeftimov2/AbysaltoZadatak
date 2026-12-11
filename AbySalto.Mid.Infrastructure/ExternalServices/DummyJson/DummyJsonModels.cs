using AbySalto.Mid.Application.Products.Dtos;

namespace AbySalto.Mid.Infrastructure.ExternalServices.DummyJson;

// Wire models for the subset of the DummyJSON product API we use. Unused fields are ignored.

internal sealed record DummyJsonProduct(
    int Id,
    string? Title,
    string? Description,
    string? Category,
    string? Brand,
    decimal Price,
    decimal DiscountPercentage,
    double Rating,
    int Stock,
    string? Thumbnail,
    List<string>? Images)
{
    public ProductDto ToDto() => new(
        Id,
        Title ?? string.Empty,
        Description ?? string.Empty,
        Category ?? string.Empty,
        Brand,
        Price,
        DiscountPercentage,
        Rating,
        Stock,
        Thumbnail ?? string.Empty,
        Images ?? []);
}

internal sealed record DummyJsonProductList(List<DummyJsonProduct>? Products, int Total, int Skip, int Limit);
