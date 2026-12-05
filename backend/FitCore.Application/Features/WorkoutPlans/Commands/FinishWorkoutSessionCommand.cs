using MediatR;

namespace FitCore.Application.Features.WorkoutPlans.Commands
{
    public record FinishWorkoutSessionCommand
    (
        Guid SessionId,
        bool Skipped,
        string? Notes,
        Guid? ScopeGymId,
        Guid? ScopeBranchId,
        Guid? CurrentUserId
    ) : IRequest<bool>;
}
