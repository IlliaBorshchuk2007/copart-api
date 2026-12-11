namespace Domain.AuctionLots;

public sealed record VehicleAttributes
{
    public string? Make { get; private set; }
    public string? Model { get; private set; }
    public int? Year { get; private set; }

    public int? Mileage { get; private set; }
    public string? Vin { get; private set; }
    public string? PrimaryDamage { get; private set; }
    public string? Location { get; private set; }
    public bool IsRunAndDrive { get; private set; }
    public decimal? EstimatedRepairCost { get; private set; }

    private VehicleAttributes() { }

    public static VehicleAttributes New(string? make, string? model, int? year, int? mileage = null, string? vin = null,
        string? primaryDamage = null, string? location = null, bool isRunAndDrive = false, decimal? estimatedRepairCost = null) => new()
    {
        Make = make,
        Model = model,
        Year = year,
        Mileage = mileage,
        Vin = vin,
        PrimaryDamage = primaryDamage,
        Location = location,
        IsRunAndDrive = isRunAndDrive,
        EstimatedRepairCost = estimatedRepairCost
    };

    public static VehicleAttributes Empty() => new();
}
