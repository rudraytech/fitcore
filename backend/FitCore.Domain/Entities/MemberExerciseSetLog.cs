using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class MemberExerciseSetLog : BaseEntity
    {
        public Guid MemberExerciseLogId { get; set; }
        public int SetNumber { get; set; }
        public int TargetReps { get; set; }
        public int ActualReps { get; set; }
        public decimal? WeightKg { get; set; }
        public int? DurationSeconds { get; set; }
        public bool IsCompleted { get; set; }

        // Navigation property
        public MemberExerciseLog? ExerciseLog { get; set; }
    }
}
