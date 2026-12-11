using Domain.AuctionLots;
using Domain.VehicleCategories;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Persistence;
public sealed class CopartDbContext(DbContextOptions<CopartDbContext> options) : DbContext(options)
{
    public DbSet<AuctionLot> AuctionLots => Set<AuctionLot>();
    public DbSet<VehicleCategory> VehicleCategories => Set<VehicleCategory>();
    public DbSet<LotCategory> LotCategories => Set<LotCategory>();
    public DbSet<LotImage> LotImages => Set<LotImage>();
    public DbSet<AuctionBid> AuctionBids => Set<AuctionBid>();
    public DbSet<WatchlistEntry> WatchlistEntries => Set<WatchlistEntry>();
    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<AuctionLotId>().HaveConversion<AuctionLotIdConverter>();
        builder.Properties<VehicleCategoryId>().HaveConversion<VehicleCategoryIdConverter>();
        builder.Properties<LotImageId>().HaveConversion<LotImageIdConverter>();
        builder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }
    protected override void OnModelCreating(ModelBuilder builder) =>
        builder.ApplyConfigurationsFromAssembly(typeof(CopartDbContext).Assembly);
}
