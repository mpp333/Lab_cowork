using Lab5.Core.Common;

namespace Lab5.Core.Storage;

public class PlaceID
{
    public long Value { get; }

    private PlaceID(long value)
    {
        Value = value;
    }

    public static Result<PlaceID> Create(long value)
    {
        if (value <= 0)
        {
            return Result<PlaceID>.Failure(CoreErrors.InvalidWarehouseID());
        }

        return Result<PlaceID>.Success(new PlaceID(value));
    }
}