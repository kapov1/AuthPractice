namespace Auth.Application.Common.Results;

public enum ErrorType
{
    None,
    Unauthenticated,
    Conflict,
    NotFound,
    Validation,
    ConcurrencyConflict
}
