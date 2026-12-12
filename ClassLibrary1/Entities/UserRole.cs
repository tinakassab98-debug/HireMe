using HireMe.Domains.Entities.Base;

namespace HireMe.Domains.Entities;

public class UserRole : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public long RoleId { get; set; }
    public Role Role { get; set; } = null!;
}