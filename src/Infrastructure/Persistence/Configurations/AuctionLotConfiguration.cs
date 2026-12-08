using Domain.AuctionLots;
using Domain.VehicleCategories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Infrastructure.Persistence.Configurations;
public sealed class AuctionLotConfiguration : IEntityTypeConfiguration<AuctionLot>
{
    public void Configure(EntityTypeBuilder<AuctionLot> builder)
    {
        builder.HasKey(x => x.Id);
builder.Property(x => x.Id).ValueGeneratedNever();
builder.Property(x => x.Title).HasMaxLength(255).IsRequired();
builder.HasIndex(x => x.Title).IsUnique();
builder.Property(x => x.Description).HasMaxLength(500).IsRequired();
builder.Property(x => x.StartingPrice).HasPrecision(12, 2).IsRequired();
builder.Property(x => x.AuctionEndsAt).IsRequired();
builder.OwnsOne(x => x.Attributes, owned => { owned.ToJson("attributes"); });
builder.Navigation(x => x.Attributes).IsRequired();
builder.Navigation(x => x.Categories).HasField("_categories").UsePropertyAccessMode(PropertyAccessMode.Field);
builder.Navigation(x => x.Images).HasField("_images").UsePropertyAccessMode(PropertyAccessMode.Field);
builder.Navigation(x => x.Bids).HasField("_bids").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
