namespace FitCore.Application.Features.WorkoutPlans.DTOs
{
    public record MemberExerciseLogDto
    (
        Guid Id,
        Guid ExerciseId,
        string ExerciseName,
        string Status,
        string? Notes,
        List<MemberExerciseSetLogDto> Sets
    );
}
