using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Roles.DTOs;
using FitCore.Application.Features.Roles.Queries;
using MediatR;

namespace FitCore.Application.Features.Roles.Handlers
{
    public class GetRolesQueryHandler : IRequestHandler<GetRolesQuery, List<RoleDto>>
    {
        private readonly IRoleService _roleService;

        public GetRolesQueryHandler(IRoleService roleService)
        {
            _roleService = roleService;
        }

        public async Task<List<RoleDto>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
        {
            return await _roleService.GetRolesAsync(cancellationToken);
        }
    }
}
