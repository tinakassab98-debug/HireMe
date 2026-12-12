using HireMe.Domains.Entities.Base;

namespace HireMe.Domains.Entities;

public class JobPosting : BaseEntity
{
    public JobPosting()
    {
        JobPostingSkills = new HashSet<JobPostingSkill>();
        JobApplications = new HashSet<JobApplication>();
        Analyses = new HashSet<Analysis>();
    }

    public long CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string? Location { get; set; }
    public DateTime PostedAt { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<JobPostingSkill> JobPostingSkills { get; set; }
    public ICollection<JobApplication> JobApplications { get; set; }
    public ICollection<Analysis> Analyses { get; set; }
}
