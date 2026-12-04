using Lab5.Core.Common;

namespace Lab5.Core.Products;

public record VolumeWeight
{
    public decimal Value { get; }

    private VolumeWeight(decimal value)
    {
        Value = value;
    }

    public static Result<VolumeWeight> Create(decimal value)
    {
        if (value <= 0)
        {
            return Result<VolumeWeight>.Failure(CoreErrors.InvalidVolumeWeight());
        }

        return Result<VolumeWeight>.Success(new VolumeWeight(value));
    }
}