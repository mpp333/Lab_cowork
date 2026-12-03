using Lab5.Core.Products;

namespace Lab5.Core.Storage;

public sealed class Place
{
    public Place(long placeID, Warehouse warehouse, PlaceKind kind, decimal maximumVolumeWeight, Place? parentPlace)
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

    public Warehouse Warehouse { get; }

    public PlaceKind Kind { get; }

    public decimal MaximumVolumeWeight { get; }

    public Place? ParentPlace { get; set; }

    public bool CanStoreInstance => Kind is PlaceKind.Pallet or PlaceKind.Container;

    public void CheckInstancePlacementViolation(IEnumerable<decimal> currentWeights, decimal instanceWeight)
    {
        if (CanStoreInstance is false)
        {
            throw new InvalidOperationException($"{Kind} {PlaceID} cannot store instances");
        }

        decimal total = currentWeights.Aggregate(instanceWeight, (current, weight) => current + weight);

        if (total > MaximumVolumeWeight)
        {
            throw new InvalidOperationException($"Place {PlaceID} volume weight limit exceed");
        }
    }

    public Instance Store(long id, Sku sku, DateOnly? expirationDate, IEnumerable<decimal> currentWeights)
    {
        if (sku.HasExpirationDate && expirationDate is null)
        {
            throw new InvalidOperationException($"Sku {sku.SkuID} requires an expiration date");
        }

        if (sku.HasExpirationDate is false && expirationDate is not null)
        {
            throw new InvalidOperationException($"Sku {sku.SkuID} doesn't have an expiration date");
        }

        CheckInstancePlacementViolation(currentWeights, sku.VolumeWeight);

        return new Instance(id, sku, expirationDate, new InstanceLocation(this.Warehouse, this));
    }

    public bool CanContain(PlaceKind childKind)
    {
        return (Kind == PlaceKind.Cell && (childKind == PlaceKind.Pallet || childKind == PlaceKind.Container))
               || (Kind == PlaceKind.Pallet && childKind == PlaceKind.Container);
    }
}