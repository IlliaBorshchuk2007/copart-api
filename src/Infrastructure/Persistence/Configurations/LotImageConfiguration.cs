using Domain.AuctionLots;
using Domain.VehicleCategories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Infrastructure.Persistence.Configurations;
public sealed class LotImageConfiguration : IEntityTypeConfiguration<LotImage>
{
    public void Configure(EntityTypeBuilder<LotImage> builder)
    {
        builder.HasKey(x => x.Id);
builder.Property(x => x.Id).ValueGeneratedNever();
builder.Property(x => x.OriginalName).IsRequired();
builder.HasOne(x => x.AuctionLot).WithMany(x => x.Images).HasForeignKey(x => x.AuctionLotId).OnDelete(DeleteBehavior.Cascade);
    }
}
