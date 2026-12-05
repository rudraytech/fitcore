namespace FitCore.Application.Features.Reports.DTOs
{
    public class MemberReportDto
    {
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int InactiveMembers { get; set; }
        public int NewMembers { get; set; }

        public List<MonthlyReportItemDto> MonthlyRegistrations { get; set; } = [];
    }
}
