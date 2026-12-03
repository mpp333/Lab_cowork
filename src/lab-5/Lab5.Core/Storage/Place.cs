namespace Lab5.Core.Storage;

public sealed class Place
{
    public Place(long placeID, Warehouse? warehouse, PlaceKind kind, decimal maximumVolumeWeight, Place? parentPlace)
    {
        if (placeID <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(placeID), "PlaceID must be positive");
        }

        PlaceID = placeID;
        Warehouse = warehouse;
        Kind = kind;
        MaximumVolumeWeight = maximumVolumeWeight;
        ParentPlace = parentPlace;
    }

    public long PlaceID { get; }

    public Warehouse? Warehouse { get; }

    public PlaceKind Kind { get; }

    public decimal MaximumVolumeWeight { get; }

    public Place? ParentPlace { get; set; }
}