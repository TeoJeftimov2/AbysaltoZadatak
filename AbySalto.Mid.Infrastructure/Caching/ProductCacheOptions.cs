using System.ComponentModel.DataAnnotations;

namespace AbySalto.Mid.Infrastructure.Caching;

public class ProductCacheOptions
{
    public const string SectionName = "ProductCache";

    /// <summary>How long products and product lists are kept before DummyJSON is asked again.</summary>
    [Range(1, 24 * 60)]
    public int ExpirationMinutes { get; init; } = 10;
}
