namespace FitCore.Application.Features.WorkoutPlans.Commands
{
    public record WorkoutPlanExerciseInput
    (
        Guid ExerciseId,
        int Sets,
        int Reps,
        int RestSeconds,
        decimal? TargetWeightKg,
        int SortOrder,
        string? Instructions
    );
}
