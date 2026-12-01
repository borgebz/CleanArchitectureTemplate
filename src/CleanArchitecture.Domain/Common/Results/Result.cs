namespace CleanArchitecture.Domain.Common.Results;

public class Result<T>
{
    private readonly T? _value;

    public bool IsSuccess { get; }

    public Error Error { get; }

    public bool IsFailure => !IsSuccess;

    public T Value => IsFailure 
        ? throw new InvalidOperationException("The value of a failed result cannot be accessed.") 
        : _value!;

    protected Result(bool isSuccess, Error error, T? value)
    {
        if (isSuccess && error != Error.None)
        {
            throw new InvalidOperationException("A successful result cannot have an error.");
        }

        if (!isSuccess)
        {
            ArgumentNullException.ThrowIfNull(error);

            if (error == Error.None)
            {
                throw new InvalidOperationException("A failed result must have an error.");
            }
        }

        IsSuccess = isSuccess;
        Error = error;
        _value = value;
    }

    public static Result<T> Success(T value) => value is null
        ? throw new InvalidOperationException("A Success Result must have a non-nullable value.")
        : new Result<T>(true, Error.None, value);

    public static Result<T> Failure(Error error) => new Result<T>(false, error, default);

    public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<Error, TResult> onFailure)
    {
        if (IsFailure)
        {
            return onFailure(Error);
        }

        return onSuccess(Value);
    }
}