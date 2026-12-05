namespace FitCore.Application.Features.Payments.DTOs
{
    public class PaymentSummaryDto
    {
        public decimal TotalCollected { get; set; }
        public decimal TotalRefunded { get; set; }
        public decimal NetCollection { get; set; }
        public decimal PendingAmount { get; set; }
        public int TotalTransactions { get; set; }
        public int PaidTransactions { get; set; }
        public int PendingTransactions { get; set; }
        public int RefundedTransactions { get; set; }
    }
}
