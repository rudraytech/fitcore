using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Memberships.Commands;
using FitCore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Memberships.Handlers
{
    public class CreateMembershipPlanCommandHandler : IRequestHandler<CreateMembershipPlanCommand, Guid>
    {
        private readonly IApplicationDbContext _context;

        public CreateMembershipPlanCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreateMembershipPlanCommand request, CancellationToken cancellationToken)
        {
            Validate(request);

            var gymId = request.ScopeGymId ?? request.GymId;

            if (request.ScopeGymId.HasValue && request.GymId != request.ScopeGymId.Value)
                throw new UnauthorizedAccessException("You cannot create a plan for another gym.");

            var branchId = request.ScopeBranchId ?? request.BranchId;

            if (request.ScopeBranchId.HasValue &&
                request.BranchId.HasValue &&
                request.BranchId != request.ScopeBranchId)
            {
                throw new UnauthorizedAccessException("You cannot create a plan for another branch.");
            }

            var gymExists = await _context.Gyms
                .AnyAsync(x => x.ID == gymId, cancellationToken);

            if (!gymExists)
                throw new InvalidOperationException("Gym group was not found.");

            if (branchId.HasValue)
            {
                var branchExists = await _context.Branches.AnyAsync(
                    x => x.ID == branchId.Value && x.GymId == gymId,
                    cancellationToken);

                if (!branchExists)
                    throw new InvalidOperationException("The selected branch does not belong to this gym.");
            }

            var code = request.Code.Trim().ToUpperInvariant();

            var duplicate = await _context.MembershipPlans.AnyAsync(
                x => x.GymId == gymId && x.Code == code,
                cancellationToken);

            if (duplicate)
                throw new InvalidOperationException("A membership plan with this code already exists.");

            var entity = new MembershipPlan
            {
                ID = Guid.NewGuid(),
                GymId = gymId,
                BranchId = branchId,
                Name = request.Name.Trim(),
                Code = code,
                Description = request.Description?.Trim(),
                DurationInDays = request.DurationInDays,
                Price = request.Price,
                RegistrationFee = request.RegistrationFee,
                TaxPercentage = request.TaxPercentage,
                IsActive = true
            };

            _context.MembershipPlans.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return entity.ID;
        }
        private static void Validate(CreateMembershipPlanCommand request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new InvalidOperationException("Plan name is required.");

            if (string.IsNullOrWhiteSpace(request.Code))
                throw new InvalidOperationException("Plan code is required.");

            if (request.DurationInDays <= 0)
                throw new InvalidOperationException("Duration must be greater than zero.");

            if (request.Price < 0 || request.RegistrationFee < 0)
                throw new InvalidOperationException("Price and registration fee cannot be negative.");

            if (request.TaxPercentage < 0 || request.TaxPercentage > 100)
                throw new InvalidOperationException("Tax percentage must be between 0 and 100.");
        }
    }
}
