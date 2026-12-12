using FluentValidation;
using HireMe.Application.Services;
using HireMe.Application.Services.RoleServices;
using HireMe.Application.Validations.ValidationModels.User;

namespace HireMe.Application.Validations.Validators.User;

public class CreateUserValidator : AbstractValidator<CreateUserValidationModel>
{
    private readonly IUserService _userService;
    private readonly IRoleService _roleService;

    public CreateUserValidator(IUserService userService, IRoleService roleService)
    {
        _userService = userService;
        _roleService = roleService;

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MustAsync(ValidateEmailUniqueness).WithMessage("Email already exists.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Invalid phone number format.")
            .MustAsync(ValidatePhoneNumberUniqueness).WithMessage("Phone number already exists.");

        RuleForEach(x => x.RolesIDs)
            .MustAsync(ValidateRolesExistence).WithMessage((x, roleID) => $"Role with ID {roleID} does not exist.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
            .Must(ValidatePasswordStrength).WithMessage("Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");
    }

    private async Task<bool> ValidateEmailUniqueness(CreateUserValidationModel model, string email, CancellationToken cancellationToken)
    {
        return !await _userService.CheckEmailExitense(email);
    }

    private async Task<bool> ValidatePhoneNumberUniqueness(CreateUserValidationModel model, string phoneNumber, CancellationToken cancellationToken)
    {
        return !await _userService.CheckPhoneNumberExistence(phoneNumber);
    }

    private async Task<bool> ValidateRolesExistence(long roleID, CancellationToken cancellationToken)
    {
        return await _roleService.CheckRoleExistence(roleID, cancellationToken);
    }

    private bool ValidatePasswordStrength(CreateUserValidationModel model, string password)
    {
        return _userService.IsPasswordValid(password);
    }
}