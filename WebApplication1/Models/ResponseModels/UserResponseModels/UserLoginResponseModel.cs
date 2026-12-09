namespace HireMe.Api.Models.ResponseModels.UserResponseModels;

public class UserLoginResponseModel
{
    public string Token { get; set; } = null!;
    public UserResponseModel User { get; set; } = null!;
}