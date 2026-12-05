namespace FitCore.Application.Features.WorkoutPlans.Commands
{
    public record ExerciseLogInput
    (
        Guid ExerciseId,
        string Status,
        string? Notes,
        List<ExerciseSetInput> Sets
    );
}
