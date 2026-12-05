namespace FitCore.Application.Features.Expenses.DTOs
{
    public class ExpenseSummaryDto
    {
        public decimal TotalExpenses { get; set; }
        public decimal PaidExpenses { get; set; }
        public decimal PendingExpenses { get; set; }
        public decimal CancelledExpenses { get; set; }
        public int TotalCount { get; set; }
        public int PaidCount { get; set; }
        public int PendingCount { get; set; }
        public decimal CurrentMonthExpenses { get; set; }
    }
}
