namespace HireMe.Application.Models.InputModels.AnalysisInputModels;

public class AnalyzeProfileInputModel
{
    public long UserID { get; set; }
    public string ProfileText { get; set; } = string.Empty;
}