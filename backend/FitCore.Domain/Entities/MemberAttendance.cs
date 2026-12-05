using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class MemberAttendance : BaseEntity
    {
        public Guid GymId { get; set; }
        public Guid BranchId { get; set; }
        public Guid MemberId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string Status { get; set; } = "Present";
        public string? Notes { get; set; }
        public Member? Member { get; set; }
        public Gym? GymGroup { get; set; }
        public Branch? Branch { get; set; }
    }
}
