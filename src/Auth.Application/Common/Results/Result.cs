namespace Auth.Application.Common.Results;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public ErrorType ErrorType { get; } = ErrorType.None;

    public static Result Success() => new();
    public static Result Failure(ErrorType errorType) => new(errorType);

    private Result()
    {
        IsSuccess = true;
    }

    private Result(ErrorType errorType)
    {
        ErrorType = errorType;
        IsSuccess = false;
    }
}
