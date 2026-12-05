
using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Roles.DTOs;
using FitCore.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Infrastructure.Identity
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly FitCoreDbContext _context;

        public RoleService(RoleManager<IdentityRole<Guid>> roleManager, FitCoreDbContext context)
        {
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<Guid> CreateRoleAsync(string name, CancellationToken cancellationToken)
        {
            name = name.Trim();

            var role = new IdentityRole<Guid>
            {
                Id = Guid.NewGuid(),
                Name = name,
                NormalizedName = name.ToUpperInvariant()
            };

            var result = await _roleManager.CreateAsync(role);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(x => x.Description));

                throw new InvalidOperationException(errors);
            }

            return role.Id;
        }

        public async Task<bool> DeleteRoleAsync(Guid roleId, CancellationToken cancellationToken)
        {
            var role = await _roleManager.FindByIdAsync(roleId.ToString());

            if (role == null)
                return false;

            var protectedRoles = new[]
            {
                "SuperAdmin",
                "Admin",
                "BranchAdmin",
                "Receptionist",
                "Accountant",
                "HRManager",
                "Trainer",
                "Member"
            };

            if (protectedRoles.Contains(role.Name, StringComparer.OrdinalIgnoreCase))
                throw new InvalidOperationException("System roles cannot be deleted.");

            if (await RoleHasUsersAsync(roleId, cancellationToken))
                throw new InvalidOperationException("This role is assigned to users and cannot be deleted.");

            var result = await _roleManager.DeleteAsync(role);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(x => x.Description));

                throw new InvalidOperationException(errors);
            }

            return true;
        }

        public async Task<bool> RoleExistsAsync(string name, CancellationToken cancellationToken)
        {
            var normalizedName = name.Trim().ToUpperInvariant();

            return await _context.Roles.AnyAsync(x => x.NormalizedName == normalizedName, cancellationToken);
        }

        public async Task<bool> RoleHasUsersAsync(Guid roleId, CancellationToken cancellationToken)
        {
            return await _context.UserRoles.AnyAsync(x => x.RoleId == roleId, cancellationToken);
        }

        public async Task<List<RoleDto>> GetRolesAsync(CancellationToken cancellationToken)
        {
            var roles = await _context.Roles.AsNoTracking().OrderBy(x => x.Name).Select(role => new RoleDto
                {
                    Id = role.Id,
                    Name = role.Name ?? string.Empty,

                    PermissionCount = _context.RolePermissions.Count(x => x.RoleId == role.Id)
                }).ToListAsync(cancellationToken);

            return roles;
        }
    }
}
