using System.ComponentModel.DataAnnotations;

namespace HireMe.Api.Models.RequestModels.UserRequestModels;

public class UserRegisterRequestModel
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email format is invalid.")]
    [MaxLength(256)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
    [MaxLength(100)]
    public string Password { get; set; } = null!;
}