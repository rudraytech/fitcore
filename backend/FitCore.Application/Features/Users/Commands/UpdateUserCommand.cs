using FitCore.Application.Features.Users.DTOs;
using MediatR;

namespace FitCore.Application.Features.Users.Commands
{
    public record UpdateUserCommand(Guid Id, UpdateUserRequest Request, Guid? GymId, Guid? BranchId, bool IsSuperAdmin) : IRequest<UserDto>;
}
