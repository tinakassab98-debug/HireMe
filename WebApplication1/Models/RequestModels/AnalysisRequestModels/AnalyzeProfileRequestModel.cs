using System.ComponentModel.DataAnnotations;

namespace HireMe.Api.Models.RequestModels.AnalysisRequestModels;

public class AnalyzeProfileRequestModel
{
    [Required(ErrorMessage = "Profile text is required.")]
    [MinLength(50, ErrorMessage = "Profile text must be at least 50 characters.")]
    [MaxLength(10000, ErrorMessage = "Profile text must not exceed 10000 characters.")]
    public string ProfileText { get; set; } = null!;
}