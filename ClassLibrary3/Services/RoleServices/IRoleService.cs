namespace HireMe.Application.Services.RoleServices;

public interface IRoleService
{
    Task<bool> CheckRoleExistence(long roleID, CancellationToken cancellationToken);
}