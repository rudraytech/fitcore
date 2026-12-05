namespace FitCore.Application.Features.Dashboard.DTOs
{
    public class DashboardSummaryDto
    {
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int InactiveMembers { get; set; }
        public int TotalEmployees { get; set; }
        public int TotalBranches { get; set; }
        public List<MonthlyMemberCountDto> MemberGrowth { get; set; } = [];
        public List<RecentMemberDto> RecentMembers { get; set; } = [];
    }
    public class MonthlyMemberCountDto
    {
        public string Month { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class RecentMemberDto
    {
        public Guid Id { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime JoiningDate { get; set; }
        public bool IsActive { get; set; }
    }
}
