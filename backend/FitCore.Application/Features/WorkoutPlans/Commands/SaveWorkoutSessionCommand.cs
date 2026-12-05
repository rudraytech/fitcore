using MediatR;

namespace FitCore.Application.Features.WorkoutPlans.Commands
{
    public record SaveWorkoutSessionCommand
    (
        Guid SessionId,
        string? Notes,
        int? DurationMinutes,
        List<ExerciseLogInput> Exercises,
        Guid? ScopeGymId,
        Guid? ScopeBranchId,
        Guid? CurrentUserId
    ) : IRequest<bool>;
}
