namespace HireMe.Api.Models.ResponseModels.UserResponseModels;

public class UserLoginResponseModel
{
    public long ID { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
    public DateTime TokenExpiration { get; init; }
}