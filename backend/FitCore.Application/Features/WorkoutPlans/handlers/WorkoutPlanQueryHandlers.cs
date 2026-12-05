using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.WorkoutPlans.DTOs;
using FitCore.Application.Features.WorkoutPlans.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.WorkoutPlans.handlers
{
    public sealed class GetWorkoutPlansQueryHandler
    : IRequestHandler<GetWorkoutPlansQuery, List<WorkoutPlanDto>>
    {
        private readonly IApplicationDbContext _db;

        public GetWorkoutPlansQueryHandler(IApplicationDbContext db) => _db = db;

        public async Task<List<WorkoutPlanDto>> Handle(
            GetWorkoutPlansQuery request,
            CancellationToken ct)
        {
            if (request.ScopeGymId.HasValue && request.GymId.HasValue &&
                request.GymId != request.ScopeGymId)
                throw new UnauthorizedAccessException("Invalid gym scope.");

            if (request.ScopeBranchId.HasValue && request.BranchId.HasValue &&
                request.BranchId != request.ScopeBranchId)
                throw new UnauthorizedAccessException("Invalid branch scope.");

            var gymId = request.ScopeGymId ?? request.GymId;
            var branchId = request.ScopeBranchId ?? request.BranchId;

            var query = _db.WorkoutPlans
                .Include(x => x.Days)
                    .ThenInclude(x => x.Exercises)
                        .ThenInclude(x => x.Exercise)
                .AsQueryable();

            if (gymId.HasValue)
                query = query.Where(x => x.GymId == gymId.Value);

            if (branchId.HasValue)
                query = query.Where(x =>
                    x.BranchId == null || x.BranchId == branchId.Value);

            if (!request.IncludeInactive)
                query = query.Where(x => x.IsActive);

            var plans = await query.OrderBy(x => x.Name).ToListAsync(ct);

            return plans.Select(x => new WorkoutPlanDto(
                x.ID, x.GymId, x.BranchId, x.Name, x.Code,
                x.Description, x.DurationInWeeks, x.Level, x.Goal, x.IsActive,
                x.Days.OrderBy(d => d.DayNumber).Select(d =>
                    new WorkoutPlanDayDto(
                        d.ID, d.DayNumber, d.DayName, d.Notes,
                        d.Exercises.OrderBy(e => e.SortOrder).Select(e =>
                            new WorkoutPlanExerciseDto(
                                e.ID, e.ExerciseId,
                                e.Exercise?.Name ?? "",
                                e.Sets, e.Reps, e.RestSeconds,
                                e.TargetWeightKg, e.SortOrder, e.Instructions
                            )).ToList()
                    )).ToList()
            )).ToList();
        }

    }

    public sealed class GetWorkoutPlanByIdQueryHandler
        : IRequestHandler<GetWorkoutPlanByIdQuery, WorkoutPlanDto>
    {
        private readonly IApplicationDbContext _db;

        public GetWorkoutPlanByIdQueryHandler(IApplicationDbContext db) => _db = db;

        public async Task<WorkoutPlanDto> Handle(
            GetWorkoutPlanByIdQuery request,
            CancellationToken ct)
        {
            var result = await _db.WorkoutPlans
                .Include(x => x.Days)
                    .ThenInclude(x => x.Exercises)
                        .ThenInclude(x => x.Exercise)
                .FirstOrDefaultAsync(x =>
                    x.ID == request.Id &&
                    (!request.ScopeGymId.HasValue ||
                     x.GymId == request.ScopeGymId.Value) &&
                    (!request.ScopeBranchId.HasValue ||
                     x.BranchId == null ||
                     x.BranchId == request.ScopeBranchId.Value), ct)
                ?? throw new KeyNotFoundException("Workout plan not found.");

            return new WorkoutPlanDto(
                result.ID, result.GymId, result.BranchId, result.Name,
                result.Code, result.Description, result.DurationInWeeks,
                result.Level, result.Goal, result.IsActive,
                result.Days.OrderBy(d => d.DayNumber).Select(d =>
                    new WorkoutPlanDayDto(
                        d.ID, d.DayNumber, d.DayName, d.Notes,
                        d.Exercises.OrderBy(e => e.SortOrder).Select(e =>
                            new WorkoutPlanExerciseDto(
                                e.ID, e.ExerciseId, e.Exercise?.Name ?? "",
                                e.Sets, e.Reps, e.RestSeconds,
                                e.TargetWeightKg, e.SortOrder, e.Instructions
                            )).ToList()
                    )).ToList());
        }
    }

    public sealed class GetExercisesQueryHandler
        : IRequestHandler<GetExercisesQuery, List<ExerciseDto>>
    {
        private readonly IApplicationDbContext _db;

        public GetExercisesQueryHandler(IApplicationDbContext db) => _db = db;

        public async Task<List<ExerciseDto>> Handle(
            GetExercisesQuery request,
            CancellationToken ct)
        {
            if (request.ScopeGymId.HasValue && request.GymId.HasValue &&
                request.ScopeGymId != request.GymId)
                throw new UnauthorizedAccessException("Invalid gym scope.");

            var gymId = request.ScopeGymId ?? request.GymId;
            var branchId = request.ScopeBranchId ?? request.BranchId;

            var query = _db.Exercises.AsQueryable();

            if (gymId.HasValue)
                query = query.Where(x => x.GymId == gymId.Value);

            if (branchId.HasValue)
                query = query.Where(x =>
                    x.BranchId == null || x.BranchId == branchId.Value);

            if (!request.IncludeInactive)
                query = query.Where(x => x.IsActive);

            if (!string.IsNullOrWhiteSpace(request.Search))
                query = query.Where(x =>
                    x.Name.Contains(request.Search) ||
                    x.Category.Contains(request.Search) ||
                    x.MuscleGroup.Contains(request.Search));

            return await query.OrderBy(x => x.Name)
                .Select(x => new ExerciseDto(
                    x.ID, x.GymId, x.BranchId, x.Name, x.Code,
                    x.Category, x.MuscleGroup, x.Equipment,
                    x.Instructions, x.VideoUrl, x.IsActive))
                .ToListAsync(ct);
        }
    }

    public sealed class GetMemberWorkoutPlansQueryHandler
        : IRequestHandler<GetMemberWorkoutPlansQuery, List<MemberWorkoutPlanDto>>
    {
        private readonly IApplicationDbContext _db;

        public GetMemberWorkoutPlansQueryHandler(IApplicationDbContext db) => _db = db;

        public async Task<List<MemberWorkoutPlanDto>> Handle(
            GetMemberWorkoutPlansQuery request,
            CancellationToken ct)
        {
            var query = _db.MemberWorkoutPlans
                .Include(x => x.Member)
                .Include(x => x.WorkoutPlan)
                .AsQueryable();

            if (request.ScopeGymId.HasValue)
                query = query.Where(x => x.GymId == request.ScopeGymId.Value);

            if (request.ScopeBranchId.HasValue)
                query = query.Where(x =>
                    x.BranchId == null || x.BranchId == request.ScopeBranchId.Value);

            if (request.MemberId.HasValue)
                query = query.Where(x => x.MemberId == request.MemberId.Value);

            return await query.OrderByDescending(x => x.StartDate)
                .Select(x => new MemberWorkoutPlanDto(
                    x.ID, x.MemberId,
                    x.Member!.FirstName + " " + x.Member.LastName,
                    x.WorkoutPlanId, x.WorkoutPlan!.Name,
                    x.TrainerId!.Value, x.StartDate, x.EndDate, x.Status, x.Notes))
                .ToListAsync(ct);
        }
    }
}
