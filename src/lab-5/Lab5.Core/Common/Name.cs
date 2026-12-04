namespace Lab5.Core.Common;

public record Name
{
    public string Value { get; }

    private Name(string value)
    {
        Value = value;
    }

    public static Result<Name> Create(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return Result<Name>.Failure(CoreErrors.InvalidName());
        }

        return Result<Name>.Success(new Name(value));
    }
}