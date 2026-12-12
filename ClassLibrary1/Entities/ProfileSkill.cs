using HireMe.Domains.Entities.Base;

namespace HireMe.Domains.Entities;

public class ProfileSkill : BaseEntity
{
    public long ProfileId { get; set; }
    public Profile Profile { get; set; } = null!;
    public long SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
    public int YearsOfExperience { get; set; }
}
