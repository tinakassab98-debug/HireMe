
namespace HireMe.Application.Models.InputModels.AnalysisInputModels;

public class AnalyzeJobMatchInputModel
{
    public long UserID { get; set; }
    public string ProfileText { get; set; } = string.Empty;
    public string JobDescription { get; set; } = string.Empty;
}

