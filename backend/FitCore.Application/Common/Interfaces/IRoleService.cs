using FitCore.Application.Features.Roles.DTOs;

namespace FitCore.Application.Common.Interfaces
{
    public interface IRoleService
    {
        Task<Guid> CreateRoleAsync(string name, CancellationToken cancellationToken);
        Task<bool> DeleteRoleAsync(Guid roleId, CancellationToken cancellationToken);
        Task<bool> RoleExistsAsync(string name, CancellationToken cancellationToken);
        Task<bool> RoleHasUsersAsync(Guid roleId, CancellationToken cancellationToken);
        Task<List<RoleDto>> GetRolesAsync(CancellationToken cancellationToken);
    }
}
