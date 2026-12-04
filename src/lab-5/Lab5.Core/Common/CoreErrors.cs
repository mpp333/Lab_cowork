using Lab5.Core.Storage;

namespace Lab5.Core.Common;

public class CoreErrors
{
    public static Error InvalidSkuID()
    {
        return new Error("Invalid Sku ID", "Sku ID must be positive");
    }

    public static Error InvalidName()
    {
        return new Error("Invalid Name", "Name must be not empty");
    }

    public static Error InvalidVolumeWeight()
    {
        return new Error("Invalid VolumeWeight", "Volume Weight must be positive");
    }

    public static Error InvalidWarehouseID()
    {
        return new Error("Invalid WarehouseID", "Warehouse ID must be positive");
    }

    public static Error PlaceID()
    {
        return new Error("Invalid PlaceID", "Place ID must be positive");
    }

    public static Error ExpirationDateRequired()
    {
        return new Error("ExpirationDate required", "Sku requires an expiration date");
    }

    public static Error ExpirationDateNotAllowed()
    {
        return new Error("ExpirationDate not allowed", "Sku doesn't have an expiration date");
    }

    public static Error InstanceNotAllowed(PlaceKind placeKind)
    {
        return new Error("Instance not allowed", $"{placeKind} cannot store instances");
    }
}