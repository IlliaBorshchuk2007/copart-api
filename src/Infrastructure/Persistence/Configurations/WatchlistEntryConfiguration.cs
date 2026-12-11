using Domain.AuctionLots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class WatchlistEntryConfiguration : IEntityTypeConfiguration<WatchlistEntry>
{
    public void Configure(EntityTypeBuilder<WatchlistEntry> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.MemberName).HasMaxLength(80).IsRequired();
        builder.HasIndex(x => new { x.MemberName, x.AuctionLotId }).IsUnique();
        builder.HasOne(x => x.AuctionLot).WithMany().HasForeignKey(x => x.AuctionLotId).OnDelete(DeleteBehavior.Cascade);
    }
}
