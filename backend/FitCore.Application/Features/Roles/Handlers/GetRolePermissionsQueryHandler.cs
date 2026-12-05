using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Roles.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Roles.Handlers
{
    public class GetRolePermissionsQueryHandler : IRequestHandler<GetRolePermissionsQuery, List<Guid>>
    {
        private readonly IApplicationDbContext _context;

        public GetRolePermissionsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Guid>> Handle(GetRolePermissionsQuery request, CancellationToken cancellationToken)
        {
            return await _context.RolePermissions.Where(x => x.RoleId == request.RoleId).Select(x => x.PermissionId).ToListAsync(cancellationToken);
        }
    }
}
