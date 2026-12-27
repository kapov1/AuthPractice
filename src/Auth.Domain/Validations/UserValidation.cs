using Auth.Domain.Constants;

namespace Auth.Domain.Validations;

public static class UserValidation
{
    public const int MinUsernameLength = 3;
    public const int MaxUsernameLength = 25;
    public const int MinPasswordLength = 8;
    public const int MaxPasswordLength = 25;
    public const int MinNameLength = 1;
    public const int MaxNameLength = 50;
    public const int MinEmailLength = 3;
    public const int MaxEmailLength = 254;
    public const int MinDescriptionLength = 10;
    public const int MaxDescriptionLength = 1000;
    public const int MinAge = 1;
    public const int MaxAge = 150;

    public static void ValidateUsername(string username)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username, nameof(username));

        ValidateOutOfRange(username, nameof(username), MinUsernameLength, MaxUsernameLength);
    }

    public static bool IsValidUsername(string username)
    {
        return !string.IsNullOrWhiteSpace(username) && IsValidLength(username, MinUsernameLength, MaxUsernameLength);
    }

    public static void ValidateName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

        ValidateOutOfRange(name, nameof(name), MinNameLength, MaxNameLength);
    }
    
    public static bool IsValidName(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && IsValidLength(name, MinNameLength, MaxNameLength);
    }

    public static void ValidateEmail(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email, nameof(email));

        ValidateOutOfRange(email, nameof(email), MinEmailLength, MaxEmailLength);
    }

    public static bool IsValidEmail(string email)
    {
        return !string.IsNullOrWhiteSpace(email) && IsValidLength(email, MinEmailLength, MaxEmailLength);
    }

    public static void ValidateDescription(string? description)
    {
        if (description is null) return;

        ArgumentException.ThrowIfNullOrWhiteSpace(description, nameof(description));

        ValidateOutOfRange(description, nameof(description), MinDescriptionLength, MaxDescriptionLength);
    }

    public static bool IsValidDescription(string? description)
    {
        if (description is null) return true;

        return !string.IsNullOrWhiteSpace(description) && IsValidLength(description, MinDescriptionLength, MaxDescriptionLength);
    }

    public static void ValidateAge(int age)
    {
        ValidateOutOfRange(age, nameof(age), MinAge, MaxAge);
    }

    public static bool IsValidAge(int age)
    {
        return IsInRange(age, MinAge, MaxAge);
    }

    public static void ValidateRole(string role)
    {
        ArgumentNullException.ThrowIfNull(role, nameof(role));

        if (!UserRoles.Roles.Contains(role))
        {
            throw new ArgumentException("Invalid role", nameof(role));
        }
    }

    public static bool IsValidRole(string role)
    {
        return role is not null && UserRoles.Roles.Contains(role);
    }

    public static void ValidatePasswordHash(string passwordHash)
    {
        ArgumentException.ThrowIfNullOrEmpty(passwordHash);
    }

    public static bool IsValidPasswordHash(string passwordHash)
    {
        return !string.IsNullOrEmpty(passwordHash);
    }

    public static void ValidatePassword(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password, nameof(password));

        ValidateOutOfRange(password, nameof(password), MinPasswordLength, MaxPasswordLength);
    }

    public static bool IsValidPassword(string password)
    {
        return !string.IsNullOrWhiteSpace(password) && IsValidLength(password, MinPasswordLength, MaxPasswordLength);
    }

    private static void ValidateOutOfRange(string value, string paramName, int min, int max)
    {
        ArgumentNullException.ThrowIfNull(value, paramName);

        if (value.Length > max)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                value,
                $"Maximum length is {max} characters.");
        }
        if (value.Length < min)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                value,
                $"Minimum length is {min} characters.");
        }
    }

    private static void ValidateOutOfRange(int value, string paramName, int min, int max)
    {
        if (value > max)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                value,
                $"Maximum Value is {max}.");
        }
        if (value < min)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                value,
                $"Minimum value is {min}.");
        }
    }

    private static bool IsValidLength(string value, int min, int max)
    {
        if (value is null) return false;

        return value.Length <= max && value.Length >= min;
    }

    private static bool IsInRange(int value, int min, int max)
    {
        return value <= max && value >= min;
    }
}
