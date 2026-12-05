namespace FitCore.Application.Features.Attendance.DTOs
{
    public class AttendanceDto
    {
        public Guid Id { get; set; }
        public Guid PersonId { get; set; }
        public string PersonName { get; set; } = string.Empty;
        public string? PersonCode { get; set; }
        public Guid GymId { get; set; }
        public Guid BranchId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
