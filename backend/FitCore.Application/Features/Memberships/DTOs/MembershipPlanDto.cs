namespace FitCore.Application.Features.Memberships.DTOs
{
    public class MembershipPlanDto
    {
        public Guid Id { get; set; }
        public Guid GymId { get; set; }
        public Guid? BranchId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DurationInDays { get; set; }
        public decimal Price { get; set; }
        public decimal RegistrationFee { get; set; }
        public decimal TaxPercentage { get; set; }
        public bool IsActive { get; set; }
    }
}
