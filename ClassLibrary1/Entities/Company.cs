using HireMe.Domains.Entities.Base;

namespace HireMe.Domains.Entities;

public class Company : BaseEntity
{
    public Company()
    {
        JobPostings = new HashSet<JobPosting>();
    }

    public string Name { get; set; } = null!;
    public string? Industry { get; set; }
    public string? Website { get; set; }
    public ICollection<JobPosting> JobPostings { get; set; }
}
