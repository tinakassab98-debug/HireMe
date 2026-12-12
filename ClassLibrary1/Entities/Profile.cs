using HireMe.Domains.Entities.Base;

namespace HireMe.Domains.Entities;

public class Profile : BaseEntity
{
    public Profile()
    {
        ProfileSkills = new HashSet<ProfileSkill>();
        Experiences = new HashSet<Experience>();
        Educations = new HashSet<Education>();
        Analyses = new HashSet<Analysis>();
    }

    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? Headline { get; set; }
    public string? Summary { get; set; }
    public string? Location { get; set; }
    public ICollection<ProfileSkill> ProfileSkills { get; set; }
    public ICollection<Experience> Experiences { get; set; }
    public ICollection<Education> Educations { get; set; }
    public ICollection<Analysis> Analyses { get; set; }
}
