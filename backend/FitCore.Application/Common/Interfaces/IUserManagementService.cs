using FitCore.Application.Features.Users.DTOs;

namespace FitCore.Application.Common.Interfaces
{
    public interface IUserManagementService
    {
        Task<List<UserDto>> GetUsersAsync(Guid? gymId, Guid? branchId, bool includeInactive, CancellationToken cancellationToken);
        Task<UserDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
        Task<UserDto> CreateUserAsync(CreateUserRequest request, Guid? gymId, Guid? branchId, CancellationToken cancellationToken);
        Task<UserDto> UpdateUserAsync(Guid userId, UpdateUserRequest request, Guid? gymId, Guid? branchId, bool isSuperAdmin, CancellationToken cancellationToken);
        Task<bool> SetUserActiveAsync(Guid userId, bool isActive, Guid? gymId, Guid? branchId, bool isSuperAdmin, CancellationToken cancellationToken);
    }
}
