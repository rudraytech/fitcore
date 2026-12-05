using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Roles.DTOs;
using FitCore.Application.Features.Roles.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Roles.Handlers
{
    public class GetPermissionsQueryHandler : IRequestHandler<GetPermissionsQuery, List<PermissionDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetPermissionsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PermissionDto>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Permissions.Where(x => x.IsActive).OrderBy(x => x.Module).ThenBy(x => x.Name).Select(x => new PermissionDto
            {
                Id = x.ID,
                Code = x.Code,
                Name = x.Name,
                Module = x.Module,
                Description = x.Description
            }).ToListAsync(cancellationToken);
        }
    }
}
