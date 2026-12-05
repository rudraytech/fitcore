using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Memberships.DTOs;
using FitCore.Application.Features.Memberships.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Memberships.Handlers
{
    public class GetMembershipPlansQueryHandler : IRequestHandler<GetMembershipPlansQuery, List<MembershipPlanDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetMembershipPlansQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<MembershipPlanDto>> Handle(GetMembershipPlansQuery request, CancellationToken cancellationToken)
        {
            var query = _context.MembershipPlans.AsNoTracking().AsQueryable();

            if (request.ScopeGymId.HasValue)
                query = query.Where(x => x.GymId == request.ScopeGymId.Value);
            else if (request.GymId.HasValue)
                query = query.Where(x => x.GymId == request.GymId.Value);

            if (request.ScopeBranchId.HasValue)
            {
                var branchId = request.ScopeBranchId.Value;

                query = query.Where(x =>
                    x.BranchId == null || x.BranchId == branchId);
            }
            else if (request.BranchId.HasValue)
            {
                var branchId = request.BranchId.Value;

                query = query.Where(x =>
                    x.BranchId == null || x.BranchId == branchId);
            }

            if (!request.IncludeInactive)
                query = query.Where(x => x.IsActive);

            return await query
                .OrderBy(x => x.Name)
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
                .ToListAsync(cancellationToken);
        }
    }
}
