namespace FitCore.Application.Features.WorkoutPlans.Commands
{
    public record WorkoutPlanDayInput
    (
        int DayNumber,
        string DayName,
        string? Notes,
        List<WorkoutPlanExerciseInput> Exercises
    );
}
