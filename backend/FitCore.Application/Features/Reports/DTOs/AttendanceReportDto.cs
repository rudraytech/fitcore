namespace FitCore.Application.Features.Reports.DTOs
{
    public class AttendanceReportDto
    {
        public int TotalVisits { get; set; }
        public int UniqueMembers { get; set; }
        public int TodayVisits { get; set; }
        public decimal AverageVisitsPerDay { get; set; }

        public List<MonthlyReportItemDto> MonthlyAttendance { get; set; } = [];
    }
}
