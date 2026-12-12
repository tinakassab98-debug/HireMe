using HireMe.Domains.Entities.Base;

namespace HireMe.Domains.Entities;

public class Experience : BaseEntity
{
    public long ProfileId { get; set; }
    public Profile Profile { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string CompanyName { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
