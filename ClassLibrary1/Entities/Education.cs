using HireMe.Domains.Entities.Base;

namespace HireMe.Domains.Entities;

public class Education : BaseEntity
{
    public long ProfileId { get; set; }
    public Profile Profile { get; set; } = null!;
    public string Institution { get; set; } = null!;
    public string Degree { get; set; } = null!;
    public string? FieldOfStudy { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
