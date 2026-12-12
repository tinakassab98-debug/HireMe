using HireMe.Domains.Entities.Base;
using HireMe.Domains.Enums;

namespace HireMe.Domains.Entities;

public class JobApplication : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public long JobPostingId { get; set; }
    public JobPosting JobPosting { get; set; } = null!;
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public DateTime AppliedAt { get; set; }
}
