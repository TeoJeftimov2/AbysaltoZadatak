using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AbySalto.Mid.Infrastructure.Persistence;

public static class DatabaseExtensions
{
    /// <summary>
    /// Applies pending EF Core migrations. Intended for development and demo setups.
    /// </summary>
    public static async Task MigrateDatabaseAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }
}
