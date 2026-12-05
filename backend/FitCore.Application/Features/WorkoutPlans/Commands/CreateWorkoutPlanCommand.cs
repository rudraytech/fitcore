using MediatR;

namespace FitCore.Application.Features.WorkoutPlans.Commands
{
    public record CreateWorkoutPlanCommand
    (
        Guid? GymId,
        Guid? BranchId,
        string Name,
        string Code,
        string? Description,
        int DurationInWeeks,
        string Level,
        string Goal,
        List<WorkoutPlanDayInput> Days,
        Guid? ScopeGymId,
        Guid? ScopeBranchId
    ) : IRequest<Guid>;
}
