using Domain.VehicleCategories;

namespace Domain.AuctionLots;

public sealed class AuctionLot
{
    private readonly List<LotCategory> _categories = [];
    private readonly List<LotImage> _images = [];

    public IReadOnlyCollection<LotCategory> Categories => _categories.AsReadOnly();
    public IReadOnlyCollection<LotImage> Images => _images.AsReadOnly();
    public AuctionLotId Id { get; private set; } = AuctionLotId.Empty();
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public VehicleAttributes Attributes { get; private set; } = VehicleAttributes.Empty();

    private AuctionLot() { }

    public static AuctionLot New(string title, string description, VehicleAttributes attributes) => new()
    {
        Id = AuctionLotId.New(),
        Title = title,
        Description = description,
        Attributes = attributes,
        CreatedAt = DateTime.UtcNow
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
}
