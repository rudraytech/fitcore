using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.WorkoutPlans.Commands;
using FitCore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.WorkoutPlans.handlers
{
    internal static class WorkoutPlanScope
    {
        public static Guid ResolveGym(Guid? requestedGym, Guid? scopeGym)
        {
            var gymId = scopeGym ?? requestedGym;

            if (gymId is null || gymId == Guid.Empty)
                throw new InvalidOperationException("A valid GymId is required.");

            if (scopeGym.HasValue && requestedGym.HasValue && requestedGym.Value != scopeGym.Value)
                throw new UnauthorizedAccessException("You cannot access this gym.");

            return gymId.Value;
        }

        public static async Task ValidateBranch(IApplicationDbContext db, Guid gymId, Guid? branchId, Guid? scopeBranchId, CancellationToken ct)
        {
            if (scopeBranchId.HasValue && branchId.HasValue && scopeBranchId.Value != branchId.Value)
                throw new UnauthorizedAccessException("You cannot access this branch.");

            if (scopeBranchId.HasValue)
                branchId = scopeBranchId;

            if (branchId.HasValue)
            {
                var exists = await db.Branches.AnyAsync(b => b.ID == branchId.Value && b.GymId == gymId, ct);

                if (!exists)
                    throw new InvalidOperationException("The selected branch does not belong to this gym.");
            }
        }

        public static async Task<WorkoutPlan> GetPlan(IApplicationDbContext db, Guid id, Guid? gymId, Guid? branchId, CancellationToken ct)
        {
            var query = db.WorkoutPlans.Include(x => x.Days).ThenInclude(x => x.Exercises).AsQueryable();

            query = query.Where(x => x.ID == id);

            if (gymId.HasValue)
                query = query.Where(x => x.GymId == gymId.Value);

            if (branchId.HasValue)
                query = query.Where(x => x.BranchId == null || x.BranchId == branchId.Value);

            return await query.FirstOrDefaultAsync(ct) ?? throw new KeyNotFoundException("Workout plan not found.");
        }

        public static async Task<Exercise> GetExercise(IApplicationDbContext db, Guid id, Guid gymId, Guid? branchId, CancellationToken ct)
        {
            var exercise = await db.Exercises.FirstOrDefaultAsync(x => x.ID == id && x.GymId == gymId && (x.BranchId == null || x.BranchId == branchId), ct);

            return exercise ?? throw new InvalidOperationException( $"Exercise {id} was not found in this gym/branch.");
        }
    }

    public sealed class CreateWorkoutPlanCommandHandler : IRequestHandler<CreateWorkoutPlanCommand, Guid>
    {
        private readonly IApplicationDbContext _db;

        public CreateWorkoutPlanCommandHandler(IApplicationDbContext db) => _db = db;

        public async Task<Guid> Handle(CreateWorkoutPlanCommand request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Code))
                throw new InvalidOperationException("Name and code are required.");

            if (request.DurationInWeeks < 1 || request.DurationInWeeks > 104)
                throw new InvalidOperationException("Duration must be between 1 and 104 weeks.");

            if (request.Days is null || request.Days.Count == 0)
                throw new InvalidOperationException("Add at least one workout day.");

            var gymId = WorkoutPlanScope.ResolveGym(request.GymId, request.ScopeGymId);

            var branchId = request.ScopeBranchId ?? request.BranchId;

            await WorkoutPlanScope.ValidateBranch(_db, gymId, branchId, request.ScopeBranchId, ct);

            var code = request.Code.Trim().ToUpperInvariant();

            if (await _db.WorkoutPlans.AnyAsync(x => x.GymId == gymId && x.Code == code, ct))
                throw new InvalidOperationException("A workout plan with this code already exists.");

            var plan = new WorkoutPlan
            {
                GymId = gymId,
                BranchId = branchId,
                Name = request.Name.Trim(),
                Code = code,
                Description = request.Description,
                DurationInWeeks = request.DurationInWeeks,
                Level = request.Level,
                Goal = request.Goal,
                IsActive = true
            };

            foreach (var dayInput in request.Days.OrderBy(x => x.DayNumber))
            {
                if (dayInput.DayNumber < 1 || dayInput.DayNumber > 7)
                    throw new InvalidOperationException("Weekly template day numbers must be between 1 and 7.");

                if (dayInput.Exercises is null || dayInput.Exercises.Count == 0)
                    throw new InvalidOperationException($"Add at least one exercise to {dayInput.DayName}.");

                var day = new WorkoutPlanDay
                {
                    DayNumber = dayInput.DayNumber,
                    DayName = dayInput.DayName.Trim(),
                    Notes = dayInput.Notes
                };

                foreach (var item in dayInput.Exercises)
                {
                    if (item.Sets < 1 || item.Reps < 1 || item.RestSeconds < 0)
                        throw new InvalidOperationException("Sets and reps must be positive; rest cannot be negative.");

                    await WorkoutPlanScope.GetExercise(
                        _db, item.ExerciseId, gymId, branchId, ct);

                    day.Exercises.Add(new WorkoutPlanExercise
                    {
                        ExerciseId = item.ExerciseId,
                        Sets = item.Sets,
                        Reps = item.Reps,
                        RestSeconds = item.RestSeconds,
                        TargetWeightKg = item.TargetWeightKg,
                        SortOrder = item.SortOrder,
                        Instructions = item.Instructions
                    });
                }

                plan.Days.Add(day);
            }

            _db.WorkoutPlans.Add(plan);
            await _db.SaveChangesAsync(ct);

            return plan.ID;
        }
    }

    public sealed class UpdateWorkoutPlanCommandHandler : IRequestHandler<UpdateWorkoutPlanCommand, bool>
    {
        private readonly IApplicationDbContext _db;

        public UpdateWorkoutPlanCommandHandler(IApplicationDbContext db) => _db = db;

        public async Task<bool> Handle(UpdateWorkoutPlanCommand request, CancellationToken ct)
        {
            var plan = await WorkoutPlanScope.GetPlan(_db, request.Id, request.ScopeGymId, request.ScopeBranchId, ct);

            if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Code))
                throw new InvalidOperationException("Name and code are required.");

            if (request.DurationInWeeks < 1 || request.DurationInWeeks > 104)
                throw new InvalidOperationException("Invalid plan duration.");

            var code = request.Code.Trim().ToUpperInvariant();

            if (await _db.WorkoutPlans.AnyAsync(x => x.GymId == plan.GymId && x.Code == code && x.ID != plan.ID, ct))
                throw new InvalidOperationException("Workout plan code already exists.");

            var branchId = request.ScopeBranchId ?? request.BranchId;

            await WorkoutPlanScope.ValidateBranch(_db, plan.GymId, branchId, request.ScopeBranchId, ct);

            plan.BranchId = branchId;
            plan.Name = request.Name.Trim();
            plan.Code = code;
            plan.Description = request.Description;
            plan.DurationInWeeks = request.DurationInWeeks;
            plan.Level = request.Level;
            plan.Goal = request.Goal;

            // Replace the editable template, not historical member logs.
            _db.WorkoutPlanExercises.RemoveRange(plan.Days.SelectMany(x => x.Exercises));

            _db.WorkoutPlanDays.RemoveRange(plan.Days);

            plan.Days.Clear();

            foreach (var input in request.Days.OrderBy(x => x.DayNumber))
            {
                if (input.DayNumber is < 1 or > 7)
                    throw new InvalidOperationException("Invalid weekly day number.");

                var day = new WorkoutPlanDay
                {
                    DayNumber = input.DayNumber,
                    DayName = input.DayName.Trim(),
                    Notes = input.Notes
                };

                foreach (var item in input.Exercises)
                {
                    await WorkoutPlanScope.GetExercise(_db, item.ExerciseId, plan.GymId, branchId, ct);

                    day.Exercises.Add(new WorkoutPlanExercise
                    {
                        ExerciseId = item.ExerciseId,
                        Sets = item.Sets,
                        Reps = item.Reps,
                        RestSeconds = item.RestSeconds,
                        TargetWeightKg = item.TargetWeightKg,
                        SortOrder = item.SortOrder,
                        Instructions = item.Instructions
                    });
                }

                plan.Days.Add(day);
            }

            await _db.SaveChangesAsync(ct);
            return true;
        }
    }

    public sealed class ChangeWorkoutPlanStatusCommandHandler : IRequestHandler<ChangeWorkoutPlanStatusCommand, bool>
    {
        private readonly IApplicationDbContext _db;

        public ChangeWorkoutPlanStatusCommandHandler(IApplicationDbContext db) => _db = db;

        public async Task<bool> Handle(ChangeWorkoutPlanStatusCommand request, CancellationToken ct)
        {
            var plan = await WorkoutPlanScope.GetPlan(_db, request.Id, request.ScopeGymId, request.ScopeBranchId, ct);

            plan.IsActive = request.IsActive;
            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}
