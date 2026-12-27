using System.ComponentModel.DataAnnotations;
using Auth.Domain.Validations;


namespace Auth.Application.DTOs;

public class UpdateUserRequest
{  
    [Required]
    [StringLength(UserValidation.MaxNameLength, MinimumLength = UserValidation.MinNameLength)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(UserValidation.MinAge, UserValidation.MaxAge)]
    public int Age { get; set; }

    [StringLength(UserValidation.MaxDescriptionLength, MinimumLength = UserValidation.MinDescriptionLength)]
    public string? Description { get; set; }
}
