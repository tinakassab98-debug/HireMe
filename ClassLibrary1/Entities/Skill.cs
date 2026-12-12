using HireMe.Domains.Entities.Base;

namespace HireMe.Domains.Entities;

public class Skill : BaseEntity
{
    public Skill()
    {
        ProfileSkills = new HashSet<ProfileSkill>();
        JobPostingSkills = new HashSet<JobPostingSkill>();
    }

    public string Name { get; set; } = null!;
    public ICollection<ProfileSkill> ProfileSkills { get; set; }
    public ICollection<JobPostingSkill> JobPostingSkills { get; set; }
}
