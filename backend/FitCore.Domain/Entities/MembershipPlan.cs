using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class MembershipPlan : BaseEntity
    {
        public Guid GymId { get; set; }
        public Guid? BranchId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DurationInDays { get; set; }
        public decimal Price { get; set; }
        public decimal RegistrationFee { get; set; }
        public decimal TaxPercentage { get; set; }
        public bool IsActive { get; set; } = true;
        public Gym? GymGroup { get; set; }
        public Branch? Branch { get; set; }
    }
}
