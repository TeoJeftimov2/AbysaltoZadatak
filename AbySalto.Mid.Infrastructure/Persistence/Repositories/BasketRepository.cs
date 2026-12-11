using AbySalto.Mid.Application.Abstractions.Persistence;
using AbySalto.Mid.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AbySalto.Mid.Infrastructure.Persistence.Repositories;

public class BasketRepository(AppDbContext db) : IBasketRepository
{
    public Task<Basket?> GetByUserAsync(int userId, CancellationToken cancellationToken = default) =>
        db.Baskets
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => b.UserId == userId, cancellationToken);

    public void Add(Basket basket) => db.Baskets.Add(basket);
}
