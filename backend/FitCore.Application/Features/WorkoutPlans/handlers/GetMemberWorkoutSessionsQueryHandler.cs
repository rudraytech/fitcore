using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.WorkoutPlans.DTOs;
using FitCore.Application.Features.WorkoutPlans.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.WorkoutPlans.handlers
{
    public sealed class GetMemberWorkoutSessionsQueryHandler
    : IRequestHandler<GetMemberWorkoutSessionsQuery, List<MemberWorkoutSessionDto>>
    {
        private readonly IApplicationDbContext _db;

        public GetMemberWorkoutSessionsQueryHandler(IApplicationDbContext db) => _db = db;

        public async Task<List<MemberWorkoutSessionDto>> Handle(
            GetMemberWorkoutSessionsQuery request,
            CancellationToken ct)
        {
            var query = _db.MemberWorkoutSessions
                .Include(x => x.MemberWorkoutPlan)
                .Include(x => x.ExerciseLogs)
                    .ThenInclude(x => x.Sets)
                .Where(x => x.MemberWorkoutPlanId == request.AssignmentId);

            if (request.ScopeGymId.HasValue)
                query = query.Where(x =>
                    x.MemberWorkoutPlan!.GymId == request.ScopeGymId.Value);

            if (request.ScopeBranchId.HasValue)
                query = query.Where(x =>
                    x.MemberWorkoutPlan!.BranchId == null ||
                    x.MemberWorkoutPlan.BranchId == request.ScopeBranchId.Value);

            if (request.CurrentUserId.HasValue)
                query = query.Where(x =>
                    x.MemberWorkoutPlan!.MemberId == request.CurrentUserId.Value);

            if (request.FromDate.HasValue)
                query = query.Where(x => x.ScheduledDate >= request.FromDate.Value);

            if (request.ToDate.HasValue)
                query = query.Where(x => x.ScheduledDate <= request.ToDate.Value);

            var sessions = await query.OrderBy(x => x.ScheduledDate).ToListAsync(ct);

            return sessions.Select(x => new MemberWorkoutSessionDto(
                x.ID, x.ScheduledDate, x.DayNumber, x.Status,
                x.StartedAtUtc, x.CompletedAtUtc, x.DurationMinutes, x.Notes,
                x.ExerciseLogs.OrderBy(e => e.SortOrder).Select(e =>
                    new MemberExerciseLogDto(
                        e.ID, e.ExerciseId, e.ExerciseName, e.Status, e.Notes,
                        e.Sets.OrderBy(s => s.SetNumber).Select(s =>
                            new MemberExerciseSetLogDto(
                                s.ID, s.SetNumber, s.TargetReps, s.ActualReps,
                                s.WeightKg, s.DurationSeconds, s.IsCompleted
                            )).ToList()
                    )).ToList()
            )).ToList();
        }
    }
}
