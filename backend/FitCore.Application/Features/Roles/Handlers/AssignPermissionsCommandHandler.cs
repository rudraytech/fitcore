using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Roles.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Roles.Handlers
{
    public class AssignPermissionsCommandHandler : IRequestHandler<AssignPermissionsCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public AssignPermissionsCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(AssignPermissionsCommand request, CancellationToken cancellationToken)
        {
            var roleExists = await _context.RolePermissions.AnyAsync(x => x.RoleId == request.RoleId, cancellationToken);

            // Validate the role through IRoleService or an appropriate
            // role repository before modifying its assignments.

            var validPermissionIds = await _context.Permissions.Where(x => request.PermissionIds.Contains(x.ID) && x.IsActive).Select(x => x.ID).ToListAsync(cancellationToken);

            if (validPermissionIds.Count != request.PermissionIds.Distinct().Count())
                throw new InvalidOperationException("One or more permissions are invalid.");

            var existing = await _context.RolePermissions.Where(x => x.RoleId == request.RoleId).ToListAsync(cancellationToken);

            _context.RolePermissions.RemoveRange(existing);

            foreach (var permissionId in validPermissionIds.Distinct())
            {
                _context.RolePermissions.Add(new Domain.Entities.RolePermission
                {
                    ID = Guid.NewGuid(),
                    RoleId = request.RoleId,
                    PermissionId = permissionId
                });
            }

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
