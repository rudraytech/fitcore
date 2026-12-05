using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.WorkoutPlans.Commands;
using FitCore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.WorkoutPlans.handlers
{
    public sealed class CreateExerciseCommandHandler : IRequestHandler<CreateExerciseCommand, Guid>
    {
        private readonly IApplicationDbContext _db;

        public CreateExerciseCommandHandler(IApplicationDbContext db) => _db = db;

        public async Task<Guid> Handle(CreateExerciseCommand request, CancellationToken ct)
        {
            var gymId = WorkoutPlanScope.ResolveGym(request.GymId, request.ScopeGymId);
            var branchId = request.ScopeBranchId ?? request.BranchId;

            await WorkoutPlanScope.ValidateBranch(_db, gymId, branchId, request.ScopeBranchId, ct);

            var code = request.Code.Trim().ToUpperInvariant();

            if (await _db.Exercises.AnyAsync(x => x.GymId == gymId && x.Code == code, ct))
                throw new InvalidOperationException("Exercise code already exists.");

            var exercise = new Exercise
            {
                GymId = gymId,
                BranchId = branchId,
                Name = request.Name.Trim(),
                Code = code,
                Category = request.Category.Trim(),
                MuscleGroup = request.MuscleGroup.Trim(),
                Equipment = request.Equipment,
                Instructions = request.Instructions,
                VideoUrl = request.VideoUrl,
                IsActive = true
            };

            _db.Exercises.Add(exercise);
            await _db.SaveChangesAsync(ct);
            return exercise.ID;
        }
    }

    public sealed class UpdateExerciseCommandHandler : IRequestHandler<UpdateExerciseCommand, bool>
    {
        private readonly IApplicationDbContext _db;

        public UpdateExerciseCommandHandler(IApplicationDbContext db) => _db = db;

        public async Task<bool> Handle(UpdateExerciseCommand request, CancellationToken ct)
        {
            var query = _db.Exercises.Where(x => x.ID == request.Id);

            if (request.ScopeGymId.HasValue)
                query = query.Where(x => x.GymId == request.ScopeGymId.Value);

            if (request.ScopeBranchId.HasValue)
                query = query.Where(x => x.BranchId == null || x.BranchId == request.ScopeBranchId.Value);

            var exercise = await query.FirstOrDefaultAsync(ct) ?? throw new KeyNotFoundException("Exercise not found.");

            var code = request.Code.Trim().ToUpperInvariant();

            if (await _db.Exercises.AnyAsync(x => x.GymId == exercise.GymId && x.Code == code && x.ID != exercise.ID, ct))
                throw new InvalidOperationException("Exercise code already exists.");

            exercise.Name = request.Name.Trim();
            exercise.Code = code;
            exercise.Category = request.Category.Trim();
            exercise.MuscleGroup = request.MuscleGroup.Trim();
            exercise.Equipment = request.Equipment;
            exercise.Instructions = request.Instructions;
            exercise.VideoUrl = request.VideoUrl;

            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}
