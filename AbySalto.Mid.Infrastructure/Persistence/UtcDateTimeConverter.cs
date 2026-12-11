using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AbySalto.Mid.Infrastructure.Persistence;

/// <summary>
/// Stores DateTime values as UTC and returns them with <see cref="DateTimeKind.Utc"/>,
/// so they serialize with a trailing "Z".
/// </summary>
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
