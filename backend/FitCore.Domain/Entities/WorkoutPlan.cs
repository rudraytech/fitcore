using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class WorkoutPlan : BaseEntity
    {
        public Guid GymId { get; set; }
        public Guid? BranchId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DurationInWeeks { get; set; }
        public string Level { get; set; } = "Beginner";
        public string Goal { get; set; } = "General Fitness";
        public bool IsActive { get; set; } = true;
        public Gym? GymGroup { get; set; }
        public Branch? Branch { get; set; }
        public ICollection<WorkoutPlanDay> Days { get; set; } = new List<WorkoutPlanDay>();
    }
}
