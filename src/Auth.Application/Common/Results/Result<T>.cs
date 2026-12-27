namespace Auth.Application.Common.Results;

public class Result<T>
{
    public T Value => IsSuccess 
        ? _value!    
        : throw new InvalidOperationException("Value is not available for a failure result.");
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public ErrorType ErrorType { get; } = ErrorType.None;

    private readonly T? _value;

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(ErrorType errorType) => new(errorType);

    private Result(T value)
    {
        _value = value;
        IsSuccess = true;
    }

    private Result(ErrorType errorType)
    {
        ErrorType = errorType;
        IsSuccess = false;
    }
}
