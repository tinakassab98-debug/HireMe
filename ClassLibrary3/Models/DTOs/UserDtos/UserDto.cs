namespace HireMe.Application.Models.DTOs.UserDtos;

public class UserDto
{
    public long ID { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string PhoneNumber { get; init; } = string.Empty;
}