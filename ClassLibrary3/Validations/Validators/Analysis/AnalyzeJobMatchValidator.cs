
using FluentValidation;
using HireMe.Application.Validations.ValidationModels.Analysis;

namespace HireMe.Application.Validations.Validators.Analysis;

public class AnalyzeJobMatchValidator : AbstractValidator<AnalyzeJobMatchValidationModel>
{
    public AnalyzeJobMatchValidator()
    {
        RuleFor(x => x.ProfileText)
            .NotEmpty().WithMessage("Profile text is required.")
            .MinimumLength(50).WithMessage("Profile text must be at least 50 characters.")
            .MaximumLength(10000).WithMessage("Profile text must not exceed 10000 characters.");

        RuleFor(x => x.JobDescription)
            .NotEmpty().WithMessage("Job description is required.")
            .MinimumLength(30).WithMessage("Job description must be at least 30 characters.")
            .MaximumLength(10000).WithMessage("Job description must not exceed 10000 characters.");
    }
}
