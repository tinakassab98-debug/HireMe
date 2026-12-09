namespace HireMe.Domains.Entities;

public class AnalysisFeedback
{
    public int Id { get; set; }
    public int AnalysisId { get; set; }
    public Analysis Analysis { get; set; } = null!;
    public string Category { get; set; } = null!;
    public string Weakness { get; set; } = null!;
    public string Suggestion { get; set; } = null!;
}