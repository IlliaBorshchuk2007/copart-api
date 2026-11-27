using Domain.AuctionLots;
using Domain.VehicleCategories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Infrastructure.Persistence.Configurations;
public sealed class LotCategoryConfiguration : IEntityTypeConfiguration<LotCategory>
{
    public void Configure(EntityTypeBuilder<LotCategory> builder)
    {
        builder.HasKey(x => new { x.VehicleCategoryId, x.AuctionLotId });
builder.HasOne(x => x.AuctionLot).WithMany(x => x.Categories).HasForeignKey(x => x.AuctionLotId).OnDelete(DeleteBehavior.Cascade);
builder.HasOne(x => x.VehicleCategory).WithMany().HasForeignKey(x => x.VehicleCategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}
