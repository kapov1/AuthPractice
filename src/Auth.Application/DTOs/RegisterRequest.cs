using System.ComponentModel.DataAnnotations;
using Auth.Domain.Validations;

namespace Auth.Application.DTOs;

public class RegisterRequest
{
    [Required]
    [StringLength(UserValidation.MaxUsernameLength, MinimumLength = UserValidation.MinUsernameLength)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(UserValidation.MaxPasswordLength, MinimumLength = UserValidation.MinPasswordLength)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [StringLength(UserValidation.MaxNameLength, MinimumLength = UserValidation.MinNameLength)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(UserValidation.MaxEmailLength, MinimumLength = UserValidation.MinEmailLength)]
    public string Email { get; set; } = string.Empty;

    [Range(UserValidation.MinAge, UserValidation.MaxAge)]
    public int Age { get; set; }

    [StringLength(UserValidation.MaxDescriptionLength, MinimumLength = UserValidation.MinDescriptionLength)]
    public string? Description { get; set; }
}
