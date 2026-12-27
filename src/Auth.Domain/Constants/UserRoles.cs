namespace Auth.Domain.Constants;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string User = "User";

    public static readonly IReadOnlySet<string> Roles = 
        new HashSet<string> { Admin, User };
}
