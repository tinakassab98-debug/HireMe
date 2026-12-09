using HireMe.Domains.Enums;

namespace HireMe.Domains.Entities;

public class Analysis
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public AnalysisType Type { get; set; }
    public string InputText { get; set; } = null!;
    public string? JobDescription { get; set; }
    public int Score { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<AnalysisFeedback> Feedbacks { get; set; } = new();
}