using FitCore.Domain.Enums;

namespace FitCore.Application.Features.Expenses.DTOs
{
    public class ExpenseDto
    {
        public Guid Id { get; set; }
        public string ExpenseNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ExpenseCategory Category { get; set; }
        public string CategoryName => Category.ToString();
        public decimal Amount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = "INR";
        public DateTime ExpenseDateUtc { get; set; }
        public ExpensePaymentMethod PaymentMethod { get; set; }
        public string PaymentMethodName => PaymentMethod.ToString();
        public ExpenseStatus Status { get; set; }
        public string StatusName => Status.ToString();
        public string? VendorName { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? TransactionReference { get; set; }
        public DateTime? PaidAtUtc { get; set; }
        public string? Notes { get; set; }
    }
}
