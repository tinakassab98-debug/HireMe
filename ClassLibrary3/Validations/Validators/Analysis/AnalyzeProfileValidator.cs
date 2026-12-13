using FluentValidation;
using HireMe.Application.Validations.ValidationModels.Analysis;

namespace HireMe.Application.Validations.Validators.Analysis;

public class AnalyzeProfileValidator : AbstractValidator<AnalyzeProfileValidationModel>
{
    public AnalyzeProfileValidator()
    {
        RuleFor(x => x.ProfileText)
            .NotEmpty().WithMessage("Profile text is required.")
            .MinimumLength(50).WithMessage("Profile text must be at least 50 characters.")
            .MaximumLength(10000).WithMessage("Profile text must not exceed 10000 characters.");
    }
}