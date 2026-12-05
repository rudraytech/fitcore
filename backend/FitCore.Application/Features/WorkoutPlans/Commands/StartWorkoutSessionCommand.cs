using MediatR;

namespace FitCore.Application.Features.WorkoutPlans.Commands
{
    public record StartWorkoutSessionCommand
    (
        Guid SessionId,
        Guid? ScopeGymId,
        Guid? ScopeBranchId,
        Guid? CurrentUserId
    ) : IRequest<bool>;
}