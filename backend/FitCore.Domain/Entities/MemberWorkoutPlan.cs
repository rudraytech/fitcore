using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class MemberWorkoutPlan : BaseEntity
    {
        public Guid GymId { get; set; }
        public Guid? BranchId { get; set; }
        public Guid MemberId { get; set; }
        public Guid WorkoutPlanId { get; set; }
        public Guid? TrainerId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

        // Active, Completed, Cancelled, Paused
        public string Status { get; set; } = "Active";
        public string? Notes { get; set; }

        // Navigation properties
        public Gym? Gym { get; set; }
        public Branch? Branch { get; set; }
        public Member? Member { get; set; }
        public WorkoutPlan? WorkoutPlan { get; set; }

        public ICollection<MemberWorkoutSession> Sessions { get; set; } = new List<MemberWorkoutSession>();

    }
}
