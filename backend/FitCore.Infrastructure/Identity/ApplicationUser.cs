using Microsoft.AspNetCore.Identity;

namespace FitCore.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        // Gym and branch access
        public Guid? GymId { get; set; }
        public Guid? BranchId { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAtUtc { get; set; }
        public DateTime? LastLoginAtUtc { get; set; }
    }
}
