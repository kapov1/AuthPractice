using System.ComponentModel.DataAnnotations;
using Auth.Domain.Validations;

namespace Auth.Application.DTOs;

public class LoginRequest
{
    [Required]
    [StringLength(UserValidation.MaxUsernameLength)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(UserValidation.MaxPasswordLength)]
    public string Password { get; set; } = string.Empty;
}
