using FitCore.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.WorkoutPlans.Commands
{
    public sealed class StartWorkoutSessionCommandHandler : IRequestHandler<StartWorkoutSessionCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        private readonly TimeProvider _timeProvider;

        public StartWorkoutSessionCommandHandler(IApplicationDbContext db, TimeProvider timeProvider)
        {
            _db = db;
            _timeProvider = timeProvider;
        }

        public async Task<bool> Handle(StartWorkoutSessionCommand request, CancellationToken ct)
        {
            var query = _db.MemberWorkoutSessions
                .Include(x => x.MemberWorkoutPlan)
                .Where(x => x.ID == request.SessionId);

            if (request.ScopeGymId.HasValue)
                query = query.Where(x =>
                    x.MemberWorkoutPlan!.GymId == request.ScopeGymId.Value);

            if (request.ScopeBranchId.HasValue)
                query = query.Where(x =>
                    x.MemberWorkoutPlan!.BranchId == null ||
                    x.MemberWorkoutPlan.BranchId == request.ScopeBranchId.Value);

            var session = await query.FirstOrDefaultAsync(ct)
                ?? throw new KeyNotFoundException("Workout session not found.");

            if (request.CurrentUserId.HasValue &&
                session.MemberWorkoutPlan!.MemberId != request.CurrentUserId.Value)
                throw new UnauthorizedAccessException(
                    "You cannot start another member's workout.");

            if (session.Status == "Completed" || session.Status == "Skipped")
                throw new InvalidOperationException("This session is already closed.");

            session.Status = "InProgress";
            session.StartedAtUtc ??= _timeProvider.GetUtcNow().UtcDateTime;

            await _db.SaveChangesAsync(ct);
            return true;
        }
    }

    public sealed class SaveWorkoutSessionCommandHandler : IRequestHandler<SaveWorkoutSessionCommand, bool>
    {
        private readonly IApplicationDbContext _db;

        public SaveWorkoutSessionCommandHandler(IApplicationDbContext db) => _db = db;

        public async Task<bool> Handle(SaveWorkoutSessionCommand request, CancellationToken ct)
        {
            var query = _db.MemberWorkoutSessions
                .Include(x => x.MemberWorkoutPlan)
                .Include(x => x.ExerciseLogs)
                    .ThenInclude(x => x.Sets)
                .Where(x => x.ID == request.SessionId);

            if (request.ScopeGymId.HasValue)
                query = query.Where(x =>
                    x.MemberWorkoutPlan!.GymId == request.ScopeGymId.Value);

            if (request.ScopeBranchId.HasValue)
                query = query.Where(x =>
                    x.MemberWorkoutPlan!.BranchId == null ||
                    x.MemberWorkoutPlan.BranchId == request.ScopeBranchId.Value);

            var session = await query.FirstOrDefaultAsync(ct)
                ?? throw new KeyNotFoundException("Workout session not found.");

            if (request.CurrentUserId.HasValue &&
                session.MemberWorkoutPlan!.MemberId != request.CurrentUserId.Value)
                throw new UnauthorizedAccessException(
                    "You cannot update another member's workout.");

            if (session.Status == "Completed" || session.Status == "Skipped")
                throw new InvalidOperationException("This session is already closed.");

            foreach (var input in request.Exercises)
            {
                var log = session.ExerciseLogs.FirstOrDefault(
                    x => x.ExerciseId == input.ExerciseId)
                    ?? throw new InvalidOperationException(
                        "An exercise does not belong to this session.");

                log.Status = input.Status;
                log.Notes = input.Notes;

                foreach (var setInput in input.Sets)
                {
                    if (setInput.SetNumber < 1 || setInput.ActualReps < 0 ||
                        setInput.TargetReps < 0 ||
                        setInput.WeightKg < 0 ||
                        setInput.DurationSeconds < 0)
                        throw new InvalidOperationException("Invalid set values.");

                    var set = log.Sets.FirstOrDefault(
                        x => x.SetNumber == setInput.SetNumber)
                        ?? throw new InvalidOperationException(
                            "Set number does not belong to this exercise.");

                    set.TargetReps = setInput.TargetReps;
                    set.ActualReps = setInput.ActualReps;
                    set.WeightKg = setInput.WeightKg;
                    set.DurationSeconds = setInput.DurationSeconds;
                    set.IsCompleted = setInput.IsCompleted;
                }
            }

            session.Notes = request.Notes;
            session.DurationMinutes = request.DurationMinutes;

            await _db.SaveChangesAsync(ct);
            return true;
        }
    }

    public sealed class FinishWorkoutSessionCommandHandler : IRequestHandler<FinishWorkoutSessionCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        private readonly TimeProvider _timeProvider;

        public FinishWorkoutSessionCommandHandler(IApplicationDbContext db, TimeProvider timeProvider)
        {
            _db = db;
            _timeProvider = timeProvider;
        }

        public async Task<bool> Handle(FinishWorkoutSessionCommand request, CancellationToken ct)
        {
            var query = _db.MemberWorkoutSessions
                .Include(x => x.MemberWorkoutPlan)
                .Where(x => x.ID == request.SessionId);

            if (request.ScopeGymId.HasValue)
                query = query.Where(x =>
                    x.MemberWorkoutPlan!.GymId == request.ScopeGymId.Value);

            if (request.ScopeBranchId.HasValue)
                query = query.Where(x =>
                    x.MemberWorkoutPlan!.BranchId == null ||
                    x.MemberWorkoutPlan.BranchId == request.ScopeBranchId.Value);

            var session = await query.FirstOrDefaultAsync(ct)
                ?? throw new KeyNotFoundException("Workout session not found.");

            if (request.CurrentUserId.HasValue &&
                session.MemberWorkoutPlan!.MemberId != request.CurrentUserId.Value)
                throw new UnauthorizedAccessException(
                    "You cannot finish another member's workout.");

            if (session.Status == "Completed" || session.Status == "Skipped")
                throw new InvalidOperationException("This session is already closed.");

            session.Status = request.Skipped ? "Skipped" : "Completed";
            session.CompletedAtUtc = _timeProvider.GetUtcNow().UtcDateTime;
            session.Notes = request.Notes;

            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}
