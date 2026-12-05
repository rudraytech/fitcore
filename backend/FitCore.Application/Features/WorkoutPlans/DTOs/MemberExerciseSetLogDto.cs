namespace FitCore.Application.Features.WorkoutPlans.DTOs
{
    public record MemberExerciseSetLogDto
    (
        Guid Id,
        int SetNumber,
        int TargetReps,
        int ActualReps,
        decimal? WeightKg,
        int? DurationSeconds,
        bool IsCompleted
    );
}
