using System.ComponentModel.DataAnnotations;

namespace AbySalto.Mid.Infrastructure.Security;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required] public string Issuer { get; init; } = null!;
    [Required] public string Audience { get; init; } = null!;

    /// <summary>HMAC-SHA256 signing key. Must be at least 32 characters.</summary>
    [Required, MinLength(32)] public string SecretKey { get; init; } = null!;

    [Range(1, 24 * 60)] public int ExpiryMinutes { get; init; } = 60;
}
