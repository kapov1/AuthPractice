using Auth.Domain.Constants;
using Auth.Domain.Validations;

namespace Auth.Domain.Entities;

public class User
{
    public int Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public IReadOnlyList<string> Roles => _roles.AsReadOnly();
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int Age { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private readonly List<string> _roles = [UserRoles.User];

    public User(
        string username,
        string passwordHash,
        string name,
        string email,
        int age,
        string? description)
    {
        ValidateArgs(username, passwordHash, name, email, age, description);

        Username = username;
        PasswordHash = passwordHash;
        Name = name;
        Email = email;
        Description = description;
        Age = age;
    }

    public void ChangeUsername(string username)
    {
        UserValidation.ValidateUsername(username);

        Username = username;
    }

    public void ChangePasswordHash(string passwordHash)
    {
        UserValidation.ValidatePasswordHash(passwordHash);

        PasswordHash = passwordHash;
    }

    public void ChangeName(string name)
    {
        UserValidation.ValidateName(name);

        Name = name;
    }

    public void AddRole(string role)
    {
        UserValidation.ValidateRole(role);

        if (HasRole(role))
        {
            throw new InvalidOperationException("Role is already added.");
        }

        _roles.Add(role);
    }

    public void RemoveRole(string role)
    {   
        UserValidation.ValidateRole(role);

        if (role == UserRoles.User)
        {
            throw new InvalidOperationException("Cannot remove the base role.");
        }

        if (!HasRole(role))
        {
            throw new InvalidOperationException("User does not have this role.");
        }

        _roles.Remove(role);
    }

    public bool HasRole(string role)
    {
        return _roles.Contains(role);
    }

    public void ChangeEmail(string email)
    {
        UserValidation.ValidateEmail(email);

        Email = email;
    }

    public void ChangeAge(int age)
    {
        UserValidation.ValidateAge(age);

        Age = age;
    }

    public void ChangeDescription(string? description)
    {
        UserValidation.ValidateDescription(description);

        Description = description;
    }

    private static void ValidateArgs(
        string username,
        string passwordHash,
        string name,
        string email,
        int age,
        string? description)
    {
        UserValidation.ValidateUsername(username);
        UserValidation.ValidatePasswordHash(passwordHash);
        UserValidation.ValidateName(name);
        UserValidation.ValidateEmail(email);
        UserValidation.ValidateAge(age);
        UserValidation.ValidateDescription(description);
    }

    private User() { }
}
