using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class MemberExerciseLog : BaseEntity
    {
        public Guid MemberWorkoutSessionId { get; set; }
        public Guid ExerciseId { get; set; }
        public string ExerciseName { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        // Pending, InProgress, Completed, Skipped
        public string Status { get; set; } = "Pending";
        public string? Notes { get; set; }
        // Navigation properties
        public MemberWorkoutSession? MemberWorkoutSession { get; set; }
        public Exercise? Exercise { get; set; }
        public ICollection<MemberExerciseSetLog> Sets { get; set; } = new List<MemberExerciseSetLog>();
    }
}
