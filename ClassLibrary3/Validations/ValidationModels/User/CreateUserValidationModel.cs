namespace HireMe.Application.Validations.ValidationModels.User;

public class CreateUserValidationModel
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public long[] RolesIDs { get; set; } = Array.Empty<long>();
}