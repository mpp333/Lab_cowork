using Lab5.Core.Common;
using Lab5.Core.Products;

namespace Lab5.Core.Storage;

public sealed class Place
{
    public Place(PlaceID placeID, WarehouseID warehouseId, PlaceKind kind, VolumeWeight maximumVolumeWeight, Place? parentPlace)
    {
        PlaceID = placeID;
        WarehouseID = warehouseId;
        Kind = kind;
        MaximumVolumeWeight = maximumVolumeWeight;
        ParentPlace = parentPlace;
    }

    public PlaceID PlaceID { get; }

    public WarehouseID WarehouseID { get; }

    public PlaceKind Kind { get; }

    public VolumeWeight MaximumVolumeWeight { get; }

    public Place? ParentPlace { get; set; }

    public bool CanStoreInstance => Kind is PlaceKind.Pallet or PlaceKind.Container;

    public Error? CheckInstancePlacementViolation(IEnumerable<VolumeWeight> currentWeights, VolumeWeight instanceWeight)
    {
        if (CanStoreInstance is false)
        {
            return CoreErrors.InstanceNotAllowed();
        }

        decimal total = currentWeights.Aggregate(instanceWeight, (current, weight) => current + weight);

        if (total > MaximumVolumeWeight)
        {
            throw new InvalidOperationException($"Place {PlaceID} volume weight limit exceed");
        }
    }

    public Result<Instance> Store(InstanceID id, Sku sku, DateOnly? expirationDate, IEnumerable<VolumeWeight> currentWeights)
    {
        if (sku.HasExpirationDate && expirationDate is null)
        {
            return Result<Instance>.Failure(CoreErrors.ExpirationDateRequired());
        }

        if (sku.HasExpirationDate is false && expirationDate is not null)
        {
            return Result<Instance>.Failure(CoreErrors.ExpirationDateNotAllowed());
        }

        /* CheckInstancePlacementViolation(currentWeights, sku.VolumeWeight); */

        return Result<Instance>.Success(new Instance(id, sku.SkuID, expirationDate, new InstanceLocation(WarehouseID, id)));
    }

    public bool CanContain(PlaceKind childKind)
    {
        return (Kind == PlaceKind.Cell && (childKind == PlaceKind.Pallet || childKind == PlaceKind.Container))
               || (Kind == PlaceKind.Pallet && childKind == PlaceKind.Container);
    }
}