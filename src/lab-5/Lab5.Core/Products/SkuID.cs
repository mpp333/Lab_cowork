using Lab5.Core.Common;

namespace Lab5.Core.Products;

public record SkuID
{
    public long Value { get; }

    private SkuID(long value)
    {
        Value = value;
    }

    public static Result<SkuID> Create(long value)
    {
        if (value <= 0)
        {
            return Result<SkuID>.Failure(CoreErrors.InvalidSkuID());
        }

        return Result<SkuID>.Success(new SkuID(value));
    }
}