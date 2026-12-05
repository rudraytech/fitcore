using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.WorkoutPlans.Commands;
using FitCore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.WorkoutPlans.handlers
{
    public sealed class AssignWorkoutPlanCommandHandler : IRequestHandler<AssignWorkoutPlanCommand, Guid>
    {
        private readonly IApplicationDbContext _db;
        private readonly IUserManagementService _service;

        public AssignWorkoutPlanCommandHandler(IApplicationDbContext db, IUserManagementService service)
        {
            _db = db;
            _service = service;
        }

        public async Task<Guid> Handle(AssignWorkoutPlanCommand request, CancellationToken ct)
        {
            if (request.StartDate < DateOnly.FromDateTime(DateTime.UtcNow.Date))
                throw new InvalidOperationException("Start date cannot be in the past.");

            var gymId = WorkoutPlanScope.ResolveGym(
                request.GymId, request.ScopeGymId);

            var branchId = request.ScopeBranchId ?? request.BranchId;

            await WorkoutPlanScope.ValidateBranch(
                _db, gymId, branchId, request.ScopeBranchId, ct);

            var plan = await _db.WorkoutPlans
                .Include(x => x.Days)
                    .ThenInclude(x => x.Exercises)
                        .ThenInclude(x => x.Exercise)
                .FirstOrDefaultAsync(x =>
                    x.ID == request.WorkoutPlanId &&
                    x.GymId == gymId &&
                    (x.BranchId == null || x.BranchId == branchId) &&
                    x.IsActive, ct)
                ?? throw new KeyNotFoundException("Active workout plan not found.");

            var member = await _db.Members.FirstOrDefaultAsync(x =>
                x.ID == request.MemberId &&
                x.GymId == gymId &&
                (branchId == null || x.BranchId == branchId), ct)
                ?? throw new InvalidOperationException(
                    "Member does not belong to this gym/branch.");

            var trainerExists = request.TrainerId != Guid.Empty && await _service.GetUserByIdAsync(request.TrainerId, ct) != null;

            if (!trainerExists)
                throw new InvalidOperationException("Trainer user was not found.");

            var endDate = request.StartDate.AddDays(
                checked(plan.DurationInWeeks * 7 - 1));

            var assignment = new MemberWorkoutPlan
            {
                GymId = gymId,
                BranchId = branchId,
                MemberId = member.ID,
                WorkoutPlanId = plan.ID,
                TrainerId = request.TrainerId,
                StartDate = request.StartDate,
                EndDate = endDate,
                Status = "Active",
                Notes = request.Notes
            };

            var sessions = new List<MemberWorkoutSession>();

            for (var date = request.StartDate; date <= endDate; date = date.AddDays(1))
            {
                var dayNumber = (int)date.DayOfWeek;
                if (dayNumber == 0) dayNumber = 7;

                var templateDay = plan.Days.FirstOrDefault(
                    x => x.DayNumber == dayNumber);

                if (templateDay is null)
                    continue;

                var session = new MemberWorkoutSession
                {
                    ScheduledDate = date,
                    DayNumber = dayNumber,
                    Status = "Pending"
                };

                foreach (var item in templateDay.Exercises.OrderBy(x => x.SortOrder))
                {
                    var log = new MemberExerciseLog
                    {
                        ExerciseId = item.ExerciseId,
                        ExerciseName = item.Exercise?.Name ?? "Exercise",
                        SortOrder = item.SortOrder,
                        Status = "Pending"
                    };

                    for (var setNumber = 1; setNumber <= item.Sets; setNumber++)
                    {
                        log.Sets.Add(new MemberExerciseSetLog
                        {
                            SetNumber = setNumber,
                            TargetReps = item.Reps,
                            ActualReps = 0,
                            WeightKg = item.TargetWeightKg,
                            IsCompleted = false
                        });
                    }

                    session.ExerciseLogs.Add(log);
                }

                sessions.Add(session);
            }

            assignment.Sessions = sessions;

            _db.MemberWorkoutPlans.Add(assignment);
            await _db.SaveChangesAsync(ct);

            return assignment.ID;
        }
    }
}
