namespace HireMe.Api.Models.RequestModels.UserRequestModels;

public class UserLoginRequestModel
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}