using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class WorkoutPlanDay : BaseEntity
    {
        public Guid WorkoutPlanId { get; set; }
        public int DayNumber { get; set; }
        public string DayName { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public WorkoutPlan? WorkoutPlan { get; set; }

        public ICollection<WorkoutPlanExercise> Exercises { get; set; } = new List<WorkoutPlanExercise>();
    }
}
