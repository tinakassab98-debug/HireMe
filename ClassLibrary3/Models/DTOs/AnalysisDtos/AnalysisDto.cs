namespace HireMe.Application.Models.DTOs.AnalysisDtos;

public class AnalysisDto
{
    public long ID { get; init; }
    public string Type { get; init; } = string.Empty;
    public int Score { get; init; }
    public DateTimeOffset CreatedAt { get; init; }

    public List<AnalysisFeedbackDto> Feedbacks { get; init; } = new();

    public List<string> MatchedRequirements { get; init; } = new();

    public List<string> MissingRequirements { get; init; } = new();
}