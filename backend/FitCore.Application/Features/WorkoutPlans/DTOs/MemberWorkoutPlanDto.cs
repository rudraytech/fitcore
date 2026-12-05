namespace FitCore.Application.Features.WorkoutPlans.DTOs
{
    public record MemberWorkoutPlanDto
    (
        Guid Id,
        Guid MemberId,
        string MemberName,
        Guid WorkoutPlanId,
        string WorkoutPlanName,
        Guid TrainerId,
        DateOnly StartDate,
        DateOnly EndDate,
        string Status,
        string? Notes
    );
}
