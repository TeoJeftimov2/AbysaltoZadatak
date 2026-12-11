using AbySalto.Mid.Application.Abstractions.Persistence;
using AbySalto.Mid.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AbySalto.Mid.Infrastructure.Persistence.Repositories;

public class FavoriteRepository(AppDbContext db) : IFavoriteRepository
{
    public Task<FavoriteProduct?> GetAsync(int userId, int productId, CancellationToken cancellationToken = default) =>
        db.FavoriteProducts.FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == productId, cancellationToken);

    public Task<bool> ExistsAsync(int userId, int productId, CancellationToken cancellationToken = default) =>
        db.FavoriteProducts.AnyAsync(f => f.UserId == userId && f.ProductId == productId, cancellationToken);

    public async Task<IReadOnlyList<FavoriteProduct>> ListByUserAsync(int userId, CancellationToken cancellationToken = default) =>
        await db.FavoriteProducts
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.AddedAt)
            .ThenByDescending(f => f.Id)
            .ToListAsync(cancellationToken);

    public void Add(FavoriteProduct favorite) => db.FavoriteProducts.Add(favorite);

    public void Remove(FavoriteProduct favorite) => db.FavoriteProducts.Remove(favorite);
}
