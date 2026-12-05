using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Memberships.Commands;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Memberships.Handlers
{
    public class UpdateMembershipPlanStatusCommandHandler : IRequestHandler<UpdateMembershipPlanStatusCommand, bool>
    {
        private readonly IApplicationDbContext _context;

        public UpdateMembershipPlanStatusCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(UpdateMembershipPlanStatusCommand request, CancellationToken cancellationToken)
        {
            var plan = await _context.MembershipPlans.FirstOrDefaultAsync(
            x => x.ID == request.Id,
            cancellationToken);

            if (plan is null)
                throw new KeyNotFoundException("Membership plan was not found.");

            if (request.ScopeGymId.HasValue && plan.GymId != request.ScopeGymId.Value)
                throw new UnauthorizedAccessException("You cannot modify a plan belonging to another gym.");

            if (request.ScopeBranchId.HasValue && plan.BranchId != request.ScopeBranchId)
                throw new UnauthorizedAccessException("You cannot modify a plan belonging to another branch.");

            plan.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
