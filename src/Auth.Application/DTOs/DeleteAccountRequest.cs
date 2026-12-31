using System.ComponentModel.DataAnnotations;
using Auth.Domain.Validations;

namespace Auth.Application.DTOs;

public class DeleteAccountRequest
{
    [Required]
    [StringLength(UserValidation.MaxPasswordLength)]
    public string Password { get; set; } = string.Empty;
}
