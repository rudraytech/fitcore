using FitCore.Application.Features.Users.DTOs;
using MediatR;

namespace FitCore.Application.Features.Users.Queries
{
    public record GetUsersQuery(Guid? GymId, Guid? BranchId, bool IncludeInactive) : IRequest<List<UserDto>>;
}
