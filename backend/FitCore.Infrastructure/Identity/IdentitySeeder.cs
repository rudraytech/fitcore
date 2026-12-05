using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FitCore.Infrastructure.Identity
{
    public class IdentitySeeder
    {
        private static readonly string[] Roles =
        {
            "SuperAdmin",
            "Admin",
            "Receptionist",
            "Trainer",
            "Member",
            "Accountant"
        };
        public static async Task SeedRolesAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole<Guid>
                        {
                            Id = Guid.NewGuid(),
                            Name = role,
                            NormalizedName = role.ToUpperInvariant()
                        });

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Could not create role {role}: " +
                            string.Join(", ",
                                result.Errors.Select(x => x.Description)));
                    }
                }
            }
        }
        public static async Task SeedSuperAdminAsync(IServiceProvider services, IConfiguration configuration)
        {
            using var scope = services.CreateScope();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var email = configuration["BootstrapSuperAdmin:Email"];
            var password = configuration["BootstrapSuperAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "SuperAdmin email and password are not configured.");
            }

            // Do not create another SuperAdmin if this email already exists.
            var existingUser = await userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                if (!await userManager.IsInRoleAsync(
                    existingUser, "SuperAdmin"))
                {
                    var roleResult = await userManager.AddToRoleAsync(
                        existingUser, "SuperAdmin");

                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            string.Join("; ",
                                roleResult.Errors.Select(e => e.Description)));
                    }
                }

                return;
            }

            var superAdmin = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                FirstName = "System",
                LastName = "Administrator",
                EmailConfirmed = true,
                IsActive = true,
                LockoutEnabled = true,
                LastLoginAtUtc = null
            };

            var createResult = await userManager.CreateAsync(
                superAdmin, password);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        createResult.Errors.Select(e => e.Description)));
            }

            var addRoleResult = await userManager.AddToRoleAsync(
                superAdmin, "SuperAdmin");

            if (!addRoleResult.Succeeded)
            {
                await userManager.DeleteAsync(superAdmin);

                throw new InvalidOperationException(
                    string.Join("; ",
                        addRoleResult.Errors.Select(e => e.Description)));
            }
        }
    }
}
