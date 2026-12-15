namespace HireMe.Application.Models.InputModels.AnalysisInputModels;

public class AnalyzePostInputModel
{
    public long UserID { get; set; }
    public string PostText { get; set; } = string.Empty;
}