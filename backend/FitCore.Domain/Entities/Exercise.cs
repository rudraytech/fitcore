using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class Exercise :BaseEntity
    {
        public Guid GymId { get; set; }
        public Guid? BranchId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string MuscleGroup { get; set; } = string.Empty;
        public string? Equipment { get; set; }
        public string? Instructions { get; set; }
        public string? VideoUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public Gym? GymGroup { get; set; }
        public Branch? Branch { get; set; }

        public ICollection<WorkoutPlanExercise> PlanExercises { get; set; } = new List<WorkoutPlanExercise>();
    }
}
