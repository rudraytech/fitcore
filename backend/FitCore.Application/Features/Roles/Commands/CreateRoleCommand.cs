using MediatR;

namespace FitCore.Application.Features.Roles.Commands
{
    public record CreateRoleCommand(string Name) : IRequest<Guid>;
}
