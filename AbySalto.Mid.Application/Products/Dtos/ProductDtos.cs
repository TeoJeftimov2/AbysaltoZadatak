using System.ComponentModel.DataAnnotations;

namespace AbySalto.Mid.Application.Products.Dtos;

/// <summary>Query string for <c>GET /api/products</c>.</summary>
/// <param name="Page">1-based page number.</param>
/// <param name="PageSize">Products per page, 1–100.</param>
/// <param name="SortBy">One of: id, title, price, rating, stock, brand, category. Omit for catalog order.</param>
/// <param name="Order">asc or desc; ignored when SortBy is omitted.</param>
public record ProductListRequest(
    [Range(1, ProductListRequest.MaxPage)] int Page = 1,
    [Range(1, ProductListRequest.MaxPageSize)] int PageSize = ProductListRequest.DefaultPageSize,
    [RegularExpression(ProductListRequest.SortByPattern,
        ErrorMessage = "SortBy must be one of: id, title, price, rating, stock, brand, category.")]
    string? SortBy = null,
    [EnumDataType(typeof(SortOrder))] SortOrder Order = SortOrder.Asc)
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const int MaxPage = 10_000;

    // Whitelist of DummyJSON fields we allow sorting on (DummyJSON silently ignores unknown fields).
    private const string SortByPattern = "^(?i:id|title|price|rating|stock|brand|category)$";
}

public record ProductDto(
    int Id,
    string Title,
    string Description,
    string Category,
    string? Brand,
    decimal Price,
    decimal DiscountPercentage,
    double Rating,
    int Stock,
    string Thumbnail,
    IReadOnlyList<string> Images);

/// <summary>Sort direction for product queries.</summary>
public enum SortOrder
{
    Asc,
    Desc,
}

/// <summary>
/// A raw catalog query in the external catalog's terms (offset-based). The products service translates
/// page/pageSize from the API into Skip/Limit.
/// </summary>
public record CatalogQuery(int Skip, int Limit, string? SortBy = null, SortOrder Order = SortOrder.Asc);

/// <summary>One slice of the catalog plus the total number of products available.</summary>
public record CatalogPage(IReadOnlyList<ProductDto> Items, int Total, int Skip, int Limit);
