using MediatR;

namespace FitCore.Application.Features.Payments.Commands
{
    public class CreateManualPaymentCommand : IRequest<Guid>
    {
        public Guid MemberId { get; set; }
        public Guid? MembershipPlanId { get; set; }
        public decimal Amount { get; set; }
        public decimal? TaxAmount { get; set; }
        public int PaymentMethod { get; set; }
        public DateTime? PaymentDateUtc { get; set; }
        public string? TransactionReference { get; set; }
        public string? Notes { get; set; }
        // Used by SuperAdmin when selecting an organization.
        public Guid? GymId { get; set; }
        public Guid? BranchId { get; set; }
    }
}
