using FitCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Country> Countries { get; }
        DbSet<State> States { get; }
        DbSet<City> Cities { get; }
        DbSet<PostalCode> PostalCodes { get; }
        DbSet<Gym> Gyms { get; }
        DbSet<Branch> Branches { get; }
        DbSet<Member> Members { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        DbSet<Employee> Employees { get; }
        DbSet<Permission> Permissions { get; }
        DbSet<RolePermission> RolePermissions { get; }
        DbSet<MemberAttendance> MemberAttendances { get; }
        DbSet<EmployeeAttendance> EmployeeAttendances { get; }
        DbSet<MembershipPlan> MembershipPlans { get; }
        DbSet<WorkoutPlan> WorkoutPlans { get; }
        DbSet<Exercise> Exercises { get; }
        DbSet<WorkoutPlanDay> WorkoutPlanDays { get; }
        DbSet<WorkoutPlanExercise> WorkoutPlanExercises { get; }
        DbSet<MemberWorkoutPlan> MemberWorkoutPlans { get; }
        DbSet<MemberWorkoutSession> MemberWorkoutSessions { get; }
        DbSet<MemberExerciseLog> MemberExerciseLogs { get; }
        DbSet<MemberExerciseSetLog> MemberExerciseSetLogs { get; }
        DbSet<Payment> Payments { get; }
        DbSet<Expense> Expenses { get; }
        DbSet<Enquiry> Enquiries { get; }
    }
}
