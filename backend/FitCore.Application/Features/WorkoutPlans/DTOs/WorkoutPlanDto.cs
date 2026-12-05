namespace FitCore.Application.Features.WorkoutPlans.DTOs
{
    public record WorkoutPlanDto
    (
        Guid Id,
        Guid GymId,
        Guid? BranchId,
        string Name,
        string Code,
        string? Description,
        int DurationInWeeks,
        string Level,
        string Goal,
        bool IsActive,
        List<WorkoutPlanDayDto> Days
    );
}
