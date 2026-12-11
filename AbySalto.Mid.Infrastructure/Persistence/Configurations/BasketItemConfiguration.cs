using AbySalto.Mid.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AbySalto.Mid.Infrastructure.Persistence.Configurations;

public class BasketItemConfiguration : IEntityTypeConfiguration<BasketItem>
{
    public void Configure(EntityTypeBuilder<BasketItem> builder)
    {
        builder.ToTable("BasketItems");
        builder.HasKey(i => i.Id);

        // One line per product in a basket; quantity is increased instead of duplicating rows.
        builder.HasIndex(i => new { i.BasketId, i.ProductId }).IsUnique();

        builder.ToTable(t => t.HasCheckConstraint("CK_BasketItems_Quantity", "[Quantity] > 0"));
    }
}
