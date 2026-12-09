namespace HireMe.Api.Models.RequestModels.UserRequestModels;

public class UserRegisterRequestModel
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}