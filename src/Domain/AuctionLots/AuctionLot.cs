using Domain.VehicleCategories;

namespace Domain.AuctionLots;

public sealed class AuctionLot
{
    private readonly List<LotCategory> _categories = [];
    private readonly List<LotImage> _images = [];
    private readonly List<AuctionBid> _bids = [];

    public IReadOnlyCollection<LotCategory> Categories => _categories.AsReadOnly();
    public IReadOnlyCollection<LotImage> Images => _images.AsReadOnly();
    public IReadOnlyCollection<AuctionBid> Bids => _bids.AsReadOnly();
    public AuctionLotId Id { get; private set; } = AuctionLotId.Empty();
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public VehicleAttributes Attributes { get; private set; } = VehicleAttributes.Empty();
    public decimal StartingPrice { get; private set; }
    public DateTime AuctionEndsAt { get; private set; }

    private AuctionLot() { }

    public static AuctionLot New(string title, string description, VehicleAttributes attributes, decimal startingPrice = 1000m) => new()
    {
        Id = AuctionLotId.New(),
        Title = title,
        Description = description,
        Attributes = attributes,
        CreatedAt = DateTime.UtcNow,
        StartingPrice = startingPrice,
        AuctionEndsAt = DateTime.UtcNow.AddHours(10)
    };

    public void UpdateDetails(string title, string description, VehicleAttributes attributes)
    {
        Title = title;
        Description = description;
        Attributes = attributes;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SyncCategories(IEnumerable<VehicleCategoryId> categoryIds)
    {
        var desiredIds = categoryIds.ToHashSet();
        _categories.RemoveAll(link => !desiredIds.Contains(link.VehicleCategoryId));
        var existingIds = _categories.Select(link => link.VehicleCategoryId).ToHashSet();
        foreach (var categoryId in desiredIds.Except(existingIds))
        {
            _categories.Add(LotCategory.New(Id, categoryId));
        }
    }

    public LotImage AddImage(string originalName)
    {
        var image = LotImage.New(originalName, Id);
        _images.Add(image);
        return image;
    }

    public decimal CurrentPrice => _bids.Count == 0 ? StartingPrice : _bids.Max(x => x.Amount);
    public AuctionStatus Status => AuctionEndsAt > DateTime.UtcNow ? AuctionStatus.Active : _bids.Count > 0 ? AuctionStatus.Sold : AuctionStatus.Removed;

    public AuctionBid PlaceBid(string bidderName, decimal amount)
    {
        if (Status != AuctionStatus.Active) throw new InvalidOperationException("Auction is closed.");
        if (amount <= CurrentPrice) throw new InvalidOperationException("Bid must be greater than the current price.");
        var bid = AuctionBid.New(Id, bidderName, amount);
        _bids.Add(bid);
        return bid;
    }

    public AuctionBid BuyNow(string buyerName, decimal amount)
    {
        var bid = PlaceBid(buyerName, amount);
        AuctionEndsAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        return bid;
    }
}
