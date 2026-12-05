using FitCore.Domain.Common;
using FitCore.Domain.Enums;

namespace FitCore.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public Guid GymId { get; set; }
        public Guid BranchId { get; set; }
        public Guid MemberId { get; set; }

        public Guid? MembershipPlanId { get; set; }

        public string ReceiptNumber { get; set; } = string.Empty;

        public decimal Amount { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }

        public string Currency { get; set; } = "INR";

        public PaymentMethod PaymentMethod { get; set; }
        public PaymentType PaymentType { get; set; }
        public PaymentStatus Status { get; set; }

        public DateTime PaymentDateUtc { get; set; }

        public string? TransactionReference { get; set; }
        public string? GatewayOrderId { get; set; }
        public string? GatewayPaymentId { get; set; }

        public string? Notes { get; set; }

        public Guid? CollectedByUserId { get; set; }

        public DateTime? RefundedAtUtc { get; set; }
        public decimal? RefundAmount { get; set; }
        public string? RefundReference { get; set; }

        public Member Member { get; set; } = null!;
        public Gym Gym { get; set; } = null!;
        public Branch Branch { get; set; } = null!;
    }
}
