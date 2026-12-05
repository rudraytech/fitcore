namespace FitCore.Application.Features.WorkoutPlans.Commands
{
    public record ExerciseSetInput
    (
        int SetNumber,
        int TargetReps,
        int ActualReps,
        decimal? WeightKg,
        int? DurationSeconds,
        bool IsCompleted
    );
}
