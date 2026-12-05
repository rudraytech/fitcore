using FitCore.Application.Features.Users.DTOs;
using MediatR;

namespace FitCore.Application.Features.Users.Queries
{
    public record GetUserByIdQuery(Guid Id) : IRequest<UserDto?>;
}
