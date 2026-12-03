using Lab5.Core.Products;

namespace Lab5.Core.Storage;

public class Instance
{
    public Instance(long instanceId, Sku? sku, DateOnly? expirationDate, InstanceLocation instanceLocation)
    {
        if (instanceId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(instanceId), "InstanceID must be positive");
        }

        if (sku is null)
        {
            throw new ArgumentNullException(nameof(sku), "Sku must be not null");
        }

        InstanceID = instanceId;
        Sku = sku;
        ExpirationDate = expirationDate;
        Status = InstanceStatus.OnStock;
        Location = instanceLocation;
    }

    public long InstanceID { get; }

    public Sku? Sku { get; }

    public DateOnly? ExpirationDate { get; }

    public InstanceStatus Status { get; set; }

    public InstanceLocation Location { get; set; }

    public DamageReason DamageReason { get; set; }
}