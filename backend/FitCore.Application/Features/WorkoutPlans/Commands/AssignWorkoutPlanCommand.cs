using MediatR;

namespace FitCore.Application.Features.WorkoutPlans.Commands
{
    public record AssignWorkoutPlanCommand
    (
        Guid? GymId,
        Guid? BranchId,
        Guid MemberId,
        Guid WorkoutPlanId,
        DateOnly StartDate,
        Guid TrainerId,
        string? Notes,
        Guid? ScopeGymId,
        Guid? ScopeBranchId
    ) : IRequest<Guid>;
}
