namespace HireMe.Api.Models.ResponseModels.AnalysisResponseModels;

public class AnalysisResponseModel
{
    public int Id { get; set; }
    public string Type { get; set; } = null!;
    public int Score { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<FeedbackResponseModel> Feedbacks { get; set; } = new();
}