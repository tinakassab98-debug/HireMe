
using FluentValidation;
using HireMe.Application.Validations.ValidationModels.Analysis;

namespace HireMe.Application.Validations.Validators.Analysis;

public class AnalyzePostValidator : AbstractValidator<AnalyzePostValidationModel>
{
    public AnalyzePostValidator()
    {
        RuleFor(x => x.PostText)
            .NotEmpty().WithMessage("Post text is required.")
            .MinimumLength(30).WithMessage("Post text must be at least 30 characters.")
            .MaximumLength(10000).WithMessage("Post text must not exceed 10000 characters.");
    }
}
