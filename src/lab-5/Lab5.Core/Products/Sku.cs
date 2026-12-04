using Lab5.Core.Common;

namespace Lab5.Core.Products;

public class Sku
{
    public Sku(SkuID skuId, Name name, bool hasExpirationDate, VolumeWeight volumeWeight)
    {
        SkuID = skuId;
        Name = name;
        HasExpirationDate = hasExpirationDate;
        VolumeWeight = volumeWeight;
    }

    public SkuID SkuID { get; }

    public Name Name { get; }

    public bool HasExpirationDate { get; }

    public VolumeWeight VolumeWeight { get; }
}