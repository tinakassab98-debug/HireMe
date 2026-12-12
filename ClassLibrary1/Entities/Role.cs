using HireMe.Domains.Entities.Base;

namespace HireMe.Domains.Entities;

public class Role : BaseEntity
{
    public Role()
    {
        UserRoles = new HashSet<UserRole>();
    }

    public string Name { get; set; } = string.Empty;
    public ICollection<UserRole> UserRoles { get; set; }
}