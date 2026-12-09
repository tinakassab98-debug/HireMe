namespace HireMe.Domains.Entities;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string Role { get; set; } = "Member";
    public List<Analysis> Analyses { get; set; } = new();
}