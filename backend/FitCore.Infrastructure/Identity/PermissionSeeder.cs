using FitCore.Domain.Entities;
using FitCore.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Infrastructure.Identity
{
    public static class PermissionSeeder
    {
        public static async Task SeedAsync(FitCoreDbContext context)
        {
            var permissions = new List<Permission>
            {
                new() { Code = "Dashboard.View", Name = "View Dashboard", Module = "Dashboard" },

                new() { Code = "Members.View", Name = "View Members", Module = "Members" },
                new() { Code = "Members.Create", Name = "Create Members", Module = "Members" },
                new() { Code = "Members.Update", Name = "Update Members", Module = "Members" },
                new() { Code = "Members.Delete", Name = "Deactivate Members", Module = "Members" },

                new() { Code = "Employees.View", Name = "View Employees", Module = "Employees" },
                new() { Code = "Employees.Create", Name = "Create Employees", Module = "Employees" },
                new() { Code = "Employees.Update", Name = "Update Employees", Module = "Employees" },
                new() { Code = "Employees.Delete", Name = "Deactivate Employees", Module = "Employees" },

                new() { Code = "Branches.View", Name = "View Branches", Module = "Branches" },
                new() { Code = "Branches.Create", Name = "Create Branches", Module = "Branches" },
                new() { Code = "Branches.Update", Name = "Update Branches", Module = "Branches" },
                new() { Code = "Branches.Delete", Name = "Deactivate Branches", Module = "Branches" },

                new() { Code = "Users.View", Name = "View Users", Module = "Users" },
                new() { Code = "Users.Create", Name = "Create Users", Module = "Users" },
                new() { Code = "Users.Update", Name = "Update Users", Module = "Users" },
                new() { Code = "Users.Delete", Name = "Deactivate Users", Module = "Users" },

                new() { Code = "Roles.View", Name = "View Roles", Module = "Roles" },
                new() { Code = "Roles.Create", Name = "Create Roles", Module = "Roles" },
                new() { Code = "Roles.Update", Name = "Update Roles", Module = "Roles" },
                new() { Code = "Roles.Delete", Name = "Delete Roles", Module = "Roles" },
                new() { Code = "Roles.AssignPermissions", Name = "Assign Permissions", Module = "Roles" },

                new() { Code = "Reports.View", Name = "View Reports", Module = "Reports" },
                new() { Code = "Finance.View", Name = "View Finance", Module = "Finance" },
                new() { Code = "Finance.Manage", Name = "Manage Finance", Module = "Finance" },
                new() { Code = "Attendance.View", Name = "View Attendance", Module = "Attendance" },
                new() { Code = "Attendance.Manage", Name = "Manage Attendance", Module = "Attendance" }
            };

            foreach (var permission in permissions)
            {
                var exists = await context.Permissions
                    .AnyAsync(x => x.Code == permission.Code);

                if (!exists)
                    context.Permissions.Add(permission);
            }

            await context.SaveChangesAsync();
        }
    }
}
