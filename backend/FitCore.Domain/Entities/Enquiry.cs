using FitCore.Domain.Common;
using FitCore.Domain.Enums;

namespace FitCore.Domain.Entities
{
    public class Enquiry : BaseEntity
    {
        public string EnquiryNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public Guid GymId { get; set; }
        public Guid BranchId { get; set; }
        public string? MembershipPlan { get; set; }
        public string EnquirySource { get; set; } = "Walk-in";
        public DateTime EnquiryDate { get; set; } = DateTime.UtcNow;
        public DateTime? FollowUpDate { get; set; }
        public EnquiryStatus Status { get; set; } = EnquiryStatus.New;
        public string? Remarks { get; set; }
        public Guid? MemberId { get; set; }
        public DateTime? ConvertedAt { get; set; }
        public Guid? ConvertedBy { get; set; }
        public Gym Gym { get; set; } = null!;
        public Branch Branch { get; set; } = null!;
        public Member? Member { get; set; }
    }
}
