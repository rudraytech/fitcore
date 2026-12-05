using MediatR;

namespace FitCore.Application.Features.WorkoutPlans.Commands
{
    public record ChangeWorkoutPlanStatusCommand
    (
        Guid Id,
        bool IsActive,
        Guid? ScopeGymId,
        Guid? ScopeBranchId
    ) : IRequest<bool>;
}
