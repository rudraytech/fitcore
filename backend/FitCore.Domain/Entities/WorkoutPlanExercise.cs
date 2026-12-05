using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class WorkoutPlanExercise : BaseEntity
    {
        public Guid WorkoutPlanDayId { get; set; }
        public Guid ExerciseId { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        public int RestSeconds { get; set; }
        public decimal? TargetWeightKg { get; set; }
        public int SortOrder { get; set; }
        public string? Instructions { get; set; }
        public WorkoutPlanDay? WorkoutPlanDay { get; set; }
        public Exercise? Exercise { get; set; }
    }
}
