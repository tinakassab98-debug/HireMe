namespace HireMe.Api.Models.ResponseModels.AnalysisResponseModels;

public class AnalysisResponseModel
{
    public long Id { get; set; }
    public string Type { get; set; } = null!;
    public int Score { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<FeedbackResponseModel> Feedbacks { get; set; } = new();

    public List<string> MatchedRequirements { get; set; } = new();

    public List<string> MissingRequirements { get; set; } = new();
}