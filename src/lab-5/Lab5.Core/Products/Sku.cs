namespace Lab5.Core.Products;

public class Sku
{
    public Sku(long skuId, string name, bool hasExpirationDate, decimal volumeWeight)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (skuId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(skuId), "SkuID must be positive");
        }

        if (volumeWeight <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(volumeWeight), "VolumeWeight must be positive");
        }

        SkuID = skuId;
        Name = name;
        HasExpirationDate = hasExpirationDate;
        VolumeWeight = volumeWeight;
    }

    public long SkuID { get; }

    public string Name { get; }

    public bool HasExpirationDate { get; }

    public decimal VolumeWeight { get; }
}