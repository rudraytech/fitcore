namespace FitCore.Application.Features.WorkoutPlans.DTOs
{
    public record ExerciseDto
    (
        Guid Id,
        Guid GymId,
        Guid? BranchId,
        string Name,
        string Code,
        string Category,
        string MuscleGroup,
        string? Equipment,
        string? Instructions,
        string? VideoUrl,
        bool IsActive
    );
}
