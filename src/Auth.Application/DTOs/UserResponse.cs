namespace Auth.Application.DTOs;

public class UserResponse
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string[] Roles { get; set; } = [];
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Age { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
