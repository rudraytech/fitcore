using MediatR;

namespace FitCore.Application.Features.WorkoutPlans.Commands
{
    public record CreateExerciseCommand
    (
        Guid? GymId,
        Guid? BranchId,
        string Name,
        string Code,
        string Category,
        string MuscleGroup,
        string? Equipment,
        string? Instructions,
        string? VideoUrl,
        Guid? ScopeGymId,
        Guid? ScopeBranchId
    ) : IRequest<Guid>;
}
