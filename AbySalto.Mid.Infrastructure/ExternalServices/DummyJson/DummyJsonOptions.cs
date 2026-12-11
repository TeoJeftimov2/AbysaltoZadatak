using System.ComponentModel.DataAnnotations;

namespace AbySalto.Mid.Infrastructure.ExternalServices.DummyJson;

public class DummyJsonOptions
{
    public const string SectionName = "DummyJson";

    [Required, Url]
    public string BaseUrl { get; init; } = "https://dummyjson.com/";

    /// <summary>Timeout for a single attempt; the overall request (including retries) gets three times this.</summary>
    [Range(1, 60)]
    public int TimeoutSeconds { get; init; } = 10;
}
