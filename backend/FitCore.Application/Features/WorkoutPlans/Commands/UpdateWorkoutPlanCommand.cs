using MediatR;

namespace FitCore.Application.Features.WorkoutPlans.Commands
{
    public record UpdateWorkoutPlanCommand
    (
        Guid Id,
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
    ) : IRequest<bool>;
}
