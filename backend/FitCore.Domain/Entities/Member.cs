using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class Member : BaseEntity
    {
        public Guid GymId { get; set; }
        public Guid BranchId { get; set; }
        public string MemberNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public DateOnly? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public DateTime JoiningDateUtc { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public Gym Gym { get; set; } = null!;
        public Branch Branch { get; set; } = null!;
    }
}