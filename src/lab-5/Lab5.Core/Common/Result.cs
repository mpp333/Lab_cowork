namespace Lab5.Core.Common;

public class Result<T>
{
    public T? Value { get; }

    public Error? Error { get; }

    private Result(T? value, Error? error)
    {
        Value = value;
        Error = error;
    }

    public static Result<T> Success(T value) /* фабрика, производящая класс */
    {
        return new Result<T>(value, null);
    }

    public static Result<T> Failure(Error error) /* T  null в дженериках и default */
    {
        return new Result<T>(default, error);
    }
}