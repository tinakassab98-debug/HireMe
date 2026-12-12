using HireMe.Domains.Entities.Base;

namespace HireMe.Domains.Entities;

public class JobPostingSkill : BaseEntity
{
    public long JobPostingId { get; set; }
    public JobPosting JobPosting { get; set; } = null!;
    public long SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
    public bool IsRequired { get; set; } = true;
}
