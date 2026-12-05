using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Users.DTOs;
using FitCore.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Infrastructure.Identity
{
    public class UserManagementService : IUserManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly FitCoreDbContext _context;

        private static readonly string[] AllowedRoles =
        {
            "Admin",
            "Receptionist",
            "Trainer",
            "Member",
            "Accountant"
        };

        public UserManagementService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<Guid>> roleManager, FitCoreDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<List<UserDto>> GetUsersAsync(Guid? gymId, Guid? branchId, bool includeInactive, CancellationToken cancellationToken)
        {
            var query = _context.Users.AsNoTracking();

            if (gymId.HasValue)
                query = query.Where(x => x.GymId == gymId.Value);

            if (branchId.HasValue)
                query = query.Where(x => x.BranchId == branchId.Value);

            if (!includeInactive)
                query = query.Where(x => x.IsActive);

            var users = await query.OrderBy(x => x.FirstName).ThenBy(x => x.LastName).ToListAsync(cancellationToken);

            var result = new List<UserDto>();

            foreach (var user in users)
                result.Add(await MapUserAsync(user));

            return result;
        }

        public async Task<UserDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null)
                return null;

            return await MapUserAsync(user);
        }

        public async Task<UserDto> CreateUserAsync(CreateUserRequest request, Guid? gymId, Guid? branchId, CancellationToken cancellationToken)
        {
            var email = request.Email.Trim();

            if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(request.Password))
            {
                throw new ArgumentException("First name, last name, email and password are required.");
            }

            var role = request.Role.Trim();

            if (!AllowedRoles.Contains(role, StringComparer.OrdinalIgnoreCase))
                throw new ArgumentException("Invalid user role.");

            role = AllowedRoles.First(x =>
                x.Equals(role, StringComparison.OrdinalIgnoreCase));

            if (!await _roleManager.RoleExistsAsync(role))
                throw new InvalidOperationException($"The role '{role}' has not been seeded.");

            if (!gymId.HasValue || !branchId.HasValue)
                throw new ArgumentException("Gym and branch assignment are required.");

            var gymExists = await _context.Gyms.AnyAsync(x => x.ID == gymId.Value && !x.IsDeleted, cancellationToken);

            if (!gymExists)
                throw new ArgumentException("Invalid or inactive gym.");

            var branchExists = await _context.Branches.AnyAsync(x => x.ID == branchId.Value && x.GymId == gymId.Value && x.IsActive, cancellationToken);

            if (!branchExists)
                throw new ArgumentException("The selected branch does not belong to this gym or is inactive.");

            var existingUser = await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
                throw new InvalidOperationException("A user with this email already exists.");

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                PhoneNumber = request.PhoneNumber?.Trim(),
                GymId = gymId,
                BranchId = branchId,
                IsActive = true,
                EmailConfirmed = false,
                CreatedAtUtc = DateTime.UtcNow
            };

            var createResult = await _userManager.CreateAsync(user, request.Password);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(string.Join("; ", createResult.Errors.Select(x => x.Description)));
            }

            var roleResult = await _userManager.AddToRoleAsync(user, role);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                throw new InvalidOperationException(string.Join("; ", roleResult.Errors.Select(x => x.Description)));
            }

            return await MapUserAsync(user);
        }

        public async Task<UserDto> UpdateUserAsync(Guid userId, UpdateUserRequest request, Guid? gymId, Guid? branchId, bool isSuperAdmin, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            if (!isSuperAdmin &&
                (user.GymId != gymId || user.BranchId != branchId))
            {
                throw new UnauthorizedAccessException("You cannot update a user outside your assigned gym and branch.");
            }

            var role = AllowedRoles.FirstOrDefault(x => x.Equals(request.Role.Trim(), StringComparison.OrdinalIgnoreCase));

            if (role == null)
                throw new ArgumentException("Invalid user role.");

            if (!await _roleManager.RoleExistsAsync(role))
                throw new InvalidOperationException(
                    $"The role '{role}' has not been seeded.");

            user.FirstName = request.FirstName.Trim();
            user.LastName = request.LastName.Trim();
            user.PhoneNumber = request.PhoneNumber?.Trim();

            var currentRoles = await _userManager.GetRolesAsync(user);

            if (currentRoles.Contains("SuperAdmin"))
                throw new InvalidOperationException("The SuperAdmin account cannot be modified here.");

            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);

            if (!removeResult.Succeeded)
                throw new InvalidOperationException(string.Join("; ", removeResult.Errors.Select(x => x.Description)));

            var addResult = await _userManager.AddToRoleAsync(user, role);

            if (!addResult.Succeeded)
            {
                if (currentRoles.Count > 0)
                    await _userManager.AddToRolesAsync(user, currentRoles);

                throw new InvalidOperationException(string.Join("; ", addResult.Errors.Select(x => x.Description)));
            }

            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
                throw new InvalidOperationException(string.Join("; ", updateResult.Errors.Select(x => x.Description)));

            return await MapUserAsync(user);
        }

        public async Task<bool> SetUserActiveAsync(Guid userId, bool isActive, Guid? gymId, Guid? branchId, bool isSuperAdmin, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            var roles = await _userManager.GetRolesAsync(user);

            // Protect the global SuperAdmin account.
            if (roles.Contains("SuperAdmin"))
                throw new InvalidOperationException("The SuperAdmin account cannot be modified here.");

            if (!isSuperAdmin &&
                (user.GymId != gymId || user.BranchId != branchId))
            {
                throw new UnauthorizedAccessException("You cannot manage a user outside your assigned gym and branch.");
            }

            user.IsActive = isActive;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));

            return true;
        }

        private async Task<UserDto> MapUserAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                GymId = user.GymId,
                BranchId = user.BranchId,
                Role = roles.FirstOrDefault() ?? string.Empty,
                IsActive = user.IsActive,
                EmailConfirmed = user.EmailConfirmed,
                CreatedAtUtc = user.CreatedAtUtc
            };
        }
    }
}
