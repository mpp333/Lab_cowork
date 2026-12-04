using Lab5.Core.Common;

namespace Lab5.Core.Storage;

public record WarehouseID
{
    public long Value { get; }

    private WarehouseID(long value)
    {
        Value = value;
    }

    public static Result<WarehouseID> Create(long value)
    {
        if (value <= 0)
        {
            return Result<WarehouseID>.Failure(CoreErrors.InvalidWarehouseID());
        }

        return Result<WarehouseID>.Success(new WarehouseID(value));
    }
}