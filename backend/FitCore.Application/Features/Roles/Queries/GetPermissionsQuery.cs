using FitCore.Application.Features.Roles.DTOs;
using MediatR;

namespace FitCore.Application.Features.Roles.Queries
{
    public record GetPermissionsQuery : IRequest<List<PermissionDto>>;
}
