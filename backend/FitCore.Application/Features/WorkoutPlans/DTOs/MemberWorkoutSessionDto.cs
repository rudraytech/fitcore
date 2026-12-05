namespace FitCore.Application.Features.WorkoutPlans.DTOs
{
    public record MemberWorkoutSessionDto
    (
        Guid Id,
        DateOnly ScheduledDate,
        int DayNumber,
        string Status,
        DateTime? StartedAtUtc,
        DateTime? CompletedAtUtc,
        int? DurationMinutes,
        string? Notes,
        List<MemberExerciseLogDto> Exercises
    );
}
