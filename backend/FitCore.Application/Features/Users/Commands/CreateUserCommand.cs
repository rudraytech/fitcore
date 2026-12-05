using FitCore.Application.Features.Users.DTOs;
using MediatR;

namespace FitCore.Application.Features.Users.Commands
{
    public record CreateUserCommand(CreateUserRequest Request, Guid? GymId, Guid? BranchId) : IRequest<UserDto>;
}
