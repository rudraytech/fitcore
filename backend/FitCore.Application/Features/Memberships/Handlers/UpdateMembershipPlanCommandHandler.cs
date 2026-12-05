using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Memberships.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Memberships.Handlers
{
    public class UpdateMembershipPlanCommandHandler : IRequestHandler<UpdateMembershipPlanCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public UpdateMembershipPlanCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateMembershipPlanCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Name) ||
            string.IsNullOrWhiteSpace(request.Code))
                throw new InvalidOperationException("Plan name and code are required.");

            if (request.DurationInDays <= 0)
                throw new InvalidOperationException("Duration must be greater than zero.");

            if (request.Price < 0 || request.RegistrationFee < 0)
                throw new InvalidOperationException("Price and registration fee cannot be negative.");

            if (request.TaxPercentage < 0 || request.TaxPercentage > 100)
                throw new InvalidOperationException("Tax percentage must be between 0 and 100.");

            var plan = await _context.MembershipPlans.FirstOrDefaultAsync(
                x => x.ID == request.Id,
                cancellationToken);

            if (plan is null)
                throw new KeyNotFoundException("Membership plan was not found.");

            EnsureScope(plan.GymId, plan.BranchId, request.ScopeGymId, request.ScopeBranchId);

            var code = request.Code.Trim().ToUpperInvariant();

            var duplicate = await _context.MembershipPlans.AnyAsync(
                x => x.ID != request.Id &&
                     x.GymId == plan.GymId &&
                     x.Code == code,
                cancellationToken);

            if (duplicate)
                throw new InvalidOperationException("A membership plan with this code already exists.");

            if (request.ScopeBranchId.HasValue)
            {
                if (request.BranchId.HasValue &&
                    request.BranchId != request.ScopeBranchId)
                    throw new UnauthorizedAccessException("You cannot assign this plan to another branch.");

                plan.BranchId = request.ScopeBranchId;
            }
            else
            {
                if (request.BranchId.HasValue)
                {
                    var branchExists = await _context.Branches.AnyAsync(
                        x => x.ID== request.BranchId.Value &&
                             x.GymId == plan.GymId,
                        cancellationToken);

                    if (!branchExists)
                        throw new InvalidOperationException("The selected branch does not belong to this gym.");
                }

                plan.BranchId = request.BranchId;
            }

            plan.Name = request.Name.Trim();
            plan.Code = code;
            plan.Description = request.Description?.Trim();
            plan.DurationInDays = request.DurationInDays;
            plan.Price = request.Price;
            plan.RegistrationFee = request.RegistrationFee;
            plan.TaxPercentage = request.TaxPercentage;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
        private static void EnsureScope(Guid gymId, Guid? branchId, Guid? scopeGymId, Guid? scopeBranchId)
        {
            if (scopeGymId.HasValue && gymId != scopeGymId.Value)
                throw new UnauthorizedAccessException("You cannot modify a plan belonging to another gym.");

            if (scopeBranchId.HasValue && branchId != scopeBranchId)
                throw new UnauthorizedAccessException("You cannot modify a plan belonging to another branch.");
        }
    }
}
