namespace FitCore.Application.Features.Reports.DTOs
{
    public class FinancialReportDto
    {
        public decimal TotalCollection { get; set; }
        public decimal TotalRefunds { get; set; }
        public decimal NetCollection { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal PaidExpenses { get; set; }
        public decimal PendingExpenses { get; set; }
        public decimal NetProfit { get; set; }
        public int TotalPayments { get; set; }
        public int SuccessfulPayments { get; set; }
        public int RefundedPayments { get; set; }

        public List<MonthlyReportItemDto> MonthlyCollection { get; set; } = [];
        public List<MonthlyReportItemDto> MonthlyExpense { get; set; } = [];
    }
}
