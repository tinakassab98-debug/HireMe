namespace HireMe.Application.Models;

public class AnalysisResult
{
    public int Score { get; set; }

    public List<FeedbackItem> Feedbacks { get; set; } = new();

    public List<string> MatchedRequirements { get; set; } = new();

    public List<string> MissingRequirements { get; set; } = new();
}