namespace FitCore.Application.Features.WorkoutPlans.DTOs
{
    public record WorkoutPlanExerciseDto
    (
        Guid? Id,
        Guid ExerciseId,
        string ExerciseName,
        int Sets,
        int Reps,
        int RestSeconds,
        decimal? TargetWeightKg,
        int SortOrder,
        string? Instructions
    );
}
