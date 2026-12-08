using Domain.AuctionLots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class AuctionBidConfiguration : IEntityTypeConfiguration<AuctionBid>
{
    public void Configure(EntityTypeBuilder<AuctionBid> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.BidderName).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Amount).HasPrecision(12, 2).IsRequired();
        builder.HasIndex(x => new { x.AuctionLotId, x.Amount });
        builder.HasOne<AuctionLot>().WithMany(x => x.Bids).HasForeignKey(x => x.AuctionLotId).OnDelete(DeleteBehavior.Cascade);
    }
}
