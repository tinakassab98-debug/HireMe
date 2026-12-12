using HireMe.Domains.Entities.Base;

namespace HireMe.Domains.Entities;

public class User : BaseEntity
{
    public User()
    {
        UserRoles = new HashSet<UserRole>();
        Analyses = new HashSet<Analysis>();
        JobApplications = new HashSet<JobApplication>();
    }

    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string PhoneNumber { get; set; } = string.Empty;
    public Profile? Profile { get; set; }
    public ICollection<UserRole> UserRoles { get; set; }
    public ICollection<Analysis> Analyses { get; set; }
    public ICollection<JobApplication> JobApplications { get; set; }
}