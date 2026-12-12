using System.ComponentModel.DataAnnotations;

namespace HireMe.Api.Models.RequestModels.UserRequestModels;

public class UserLoginRequestModel
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email format is invalid.")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = null!;
}