namespace FitCore.Application.Features.Reports.DTOs
{
    public class DashboardReportDto
    {
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int InactiveMembers { get; set; }
        public int NewMembersThisMonth { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal PaidExpenses { get; set; }
        public decimal PendingExpenses { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal TotalRefunds { get; set; }
        public decimal NetRevenue { get; set; }
        public decimal NetProfit { get; set; }
        public int TodayAttendance { get; set; }
        public int TotalBranches { get; set; }

        public List<MonthlyReportItemDto> MonthlyRevenue { get; set; } = [];
        public List<MonthlyReportItemDto> MonthlyExpenses { get; set; } = [];
    }
    public class MonthlyReportItemDto
    {
        public string Month { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
