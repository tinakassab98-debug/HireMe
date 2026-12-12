using HireMe.Domains.Entities;
using HireMe.Domains.Repositories;

namespace HireMe.Application.Services.RoleServices;

internal class RoleService : IRoleService
{
    private readonly IRepository<Role> _roleRepository;

    public RoleService(IRepository<Role> roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<bool> CheckRoleExistence(long roleID, CancellationToken cancellationToken)
    {
        return await _roleRepository.Any(x => x.ID == roleID, cancellationToken);
    }
}