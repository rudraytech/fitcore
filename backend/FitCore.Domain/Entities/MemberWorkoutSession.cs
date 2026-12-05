using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class MemberWorkoutSession : BaseEntity
    {
        public Guid MemberWorkoutPlanId { get; set; }

        public DateOnly ScheduledDate { get; set; }

        // Monday = 1, Tuesday = 2 ... Sunday = 7
        public int DayNumber { get; set; }

        // Pending, InProgress, Completed, Skipped
        public string Status { get; set; } = "Pending";

        public DateTime? StartedAtUtc { get; set; }
        public DateTime? CompletedAtUtc { get; set; }

        public int? DurationMinutes { get; set; }

        public string? Notes { get; set; }

        // Navigation properties
        public MemberWorkoutPlan? MemberWorkoutPlan { get; set; }

        public ICollection<MemberExerciseLog> ExerciseLogs { get; set; } = new List<MemberExerciseLog>();
    }
}
