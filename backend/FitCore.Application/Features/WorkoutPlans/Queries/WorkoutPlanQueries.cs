using FitCore.Application.Features.WorkoutPlans.DTOs;
using MediatR;

namespace FitCore.Application.Features.WorkoutPlans.Queries
{
    public record GetWorkoutPlansQuery(
    Guid? GymId,
    Guid? BranchId,
    bool IncludeInactive,
    Guid? ScopeGymId,
    Guid? ScopeBranchId) : IRequest<List<WorkoutPlanDto>>;

    public record GetWorkoutPlanByIdQuery(
        Guid Id,
        Guid? ScopeGymId,
        Guid? ScopeBranchId) : IRequest<WorkoutPlanDto>;

    public record GetExercisesQuery(
        Guid? GymId,
        Guid? BranchId,
        bool IncludeInactive,
        string? Search,
        Guid? ScopeGymId,
        Guid? ScopeBranchId) : IRequest<List<ExerciseDto>>;

    public record GetMemberWorkoutPlansQuery(
        Guid? MemberId,
        Guid? ScopeGymId,
        Guid? ScopeBranchId) : IRequest<List<MemberWorkoutPlanDto>>;

    public record GetMemberWorkoutSessionsQuery(
        Guid AssignmentId,
        DateOnly? FromDate,
        DateOnly? ToDate,
        Guid? ScopeGymId,
        Guid? ScopeBranchId,
        Guid? CurrentUserId) : IRequest<List<MemberWorkoutSessionDto>>;

    public record GetWorkoutProgressQuery(
        Guid MemberId,
        DateOnly? FromDate,
        DateOnly? ToDate,
        Guid? ScopeGymId,
        Guid? ScopeBranchId) : IRequest<object>;
}
