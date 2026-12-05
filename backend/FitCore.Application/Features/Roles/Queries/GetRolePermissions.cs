using MediatR;

namespace FitCore.Application.Features.Roles.Queries
{
    public record GetRolePermissionsQuery(Guid RoleId) : IRequest<List<Guid>>;
}
