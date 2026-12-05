namespace FitCore.Application.Features.WorkoutPlans.DTOs
{
    public record WorkoutPlanDayDto
    (
        Guid? Id,
        int DayNumber,
        string DayName,
        string? Notes,
        List<WorkoutPlanExerciseDto> Exercises
    );
}
