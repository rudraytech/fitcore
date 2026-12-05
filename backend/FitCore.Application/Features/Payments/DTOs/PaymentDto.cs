namespace FitCore.Application.Features.Payments.DTOs
{
    public class PaymentDto
    {
        public Guid Id { get; set; }
        public Guid MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string MemberNumber { get; set; } = string.Empty;
        public string ReceiptNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal RefundAmount { get; set; }
        public string Currency { get; set; } = "INR";
        public int PaymentMethod { get; set; }
        public string PaymentMethodName { get; set; } = string.Empty;
        public int PaymentType { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public DateTime PaymentDateUtc { get; set; }
        public string? TransactionReference { get; set; }
        public string? Notes { get; set; }
    }
}
