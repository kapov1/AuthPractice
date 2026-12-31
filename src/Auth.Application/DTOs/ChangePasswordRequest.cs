using System.ComponentModel.DataAnnotations;
using Auth.Domain.Validations;

namespace Auth.Application.DTOs;

public class ChangePasswordRequest
{
    [Required]
    [StringLength(UserValidation.MaxPasswordLength)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(UserValidation.MaxPasswordLength, MinimumLength = UserValidation.MinPasswordLength)]
    public string NewPassword { get; set; } = string.Empty;
}
