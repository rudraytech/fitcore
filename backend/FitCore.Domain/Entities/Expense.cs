using FitCore.Domain.Common;
using FitCore.Domain.Enums;

namespace FitCore.Domain.Entities
{
    public class Expense : BaseEntity
    {
        public Guid GymId { get; set; }
        public Guid BranchId { get; set; }
        public string ExpenseNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ExpenseCategory Category { get; set; }
        public decimal Amount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = "INR";
        public DateTime ExpenseDateUtc { get; set; }
        public ExpensePaymentMethod PaymentMethod { get; set; }
        public ExpenseStatus Status { get; set; } = ExpenseStatus.Pending;
        public string? VendorName { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? TransactionReference { get; set; }
        public DateTime? PaidAtUtc { get; set; }
        public string? Notes { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public bool IsActive { get; set; }
    }
}
