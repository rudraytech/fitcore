using FitCore.Application.Features.Authentication.Dtos;
using MediatR;

namespace FitCore.Application.Features.Authentication.Queries
{
    public record GetCurrentUserQuery(Guid UserId) : IRequest<CurrentUserDto>;
}
