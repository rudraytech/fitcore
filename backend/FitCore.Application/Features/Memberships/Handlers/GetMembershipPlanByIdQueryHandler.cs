using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Memberships.DTOs;
using FitCore.Application.Features.Memberships.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Memberships.Handlers
{
    public class GetMembershipPlanByIdQueryHandler : IRequestHandler<GetMembershipPlanByIdQuery, MembershipPlanDto?>
    {
        private readonly IApplicationDbContext _context;

        public GetMembershipPlanByIdQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MembershipPlanDto?> Handle(GetMembershipPlanByIdQuery request, CancellationToken cancellationToken)
        {
            var query = _context.MembershipPlans
            .AsNoTracking()
            .Where(x => x.ID == request.Id);

            if (request.ScopeGymId.HasValue)
                query = query.Where(x => x.GymId == request.ScopeGymId.Value);

            if (request.ScopeBranchId.HasValue)
            {
                var branchId = request.ScopeBranchId.Value;
                query = query.Where(x => x.BranchId == null || x.BranchId == branchId);
            }

            return await query
                .Select(x => new MembershipPlanDto
                {
                    Id = x.ID,
                    GymId = x.GymId,
                    BranchId = x.BranchId,
                    Name = x.Name,
                    Code = x.Code,
                    Description = x.Description,
                    DurationInDays = x.DurationInDays,
                    Price = x.Price,
                    RegistrationFee = x.RegistrationFee,
                    TaxPercentage = x.TaxPercentage,
                    IsActive = x.IsActive
                })
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
