using HireMe.Domains.Entities.Base;
using HireMe.Domains.Enums;

namespace HireMe.Domains.Entities;

public class Analysis : BaseEntity
{
    public Analysis()
    {
        Feedbacks = new HashSet<AnalysisFeedback>();
    }

    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public long? ProfileId { get; set; }
    public Profile? Profile { get; set; }
    public long? JobPostingId { get; set; }
    public JobPosting? JobPosting { get; set; }
    public AnalysisType Type { get; set; }
    public string InputText { get; set; } = null!;
    public string? JobDescription { get; set; }
    public int Score { get; set; }

    public string MatchedRequirementsJson { get; set; } = "[]";
    public string MissingRequirementsJson { get; set; } = "[]";

    public ICollection<AnalysisFeedback> Feedbacks { get; set; }
}