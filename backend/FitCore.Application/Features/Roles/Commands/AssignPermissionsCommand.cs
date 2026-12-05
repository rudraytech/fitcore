using MediatR;

namespace FitCore.Application.Features.Roles.Commands
{
    public record AssignPermissionsCommand(Guid RoleId, List<Guid> PermissionIds) : IRequest<bool>;
}
