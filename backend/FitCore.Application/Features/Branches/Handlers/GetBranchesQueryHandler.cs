using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Branches.DTOs;
using FitCore.Application.Features.Branches.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Branches.Handlers
{
    public class GetBranchesQueryHandler : IRequestHandler<GetBranchesQuery, List<BranchDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetBranchesQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<BranchDto>> Handle(GetBranchesQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Branches.AsNoTracking();

            if (request.GymId.HasValue)
                query = query.Where(x => x.GymId == request.GymId.Value);

            if (!request.IncludeInactive)
                query = query.Where(x => x.IsActive);

            return await query.OrderBy(x => x.Name).Select(x => new BranchDto
                {
                    Id = x.ID,
                    GymId = x.GymId,
                    Name = x.Name,
                    Code = x.Code,
                    Description = x.Description,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    CountryId = x.CountryId,
                    StateId = x.StateId,
                    CityId = x.CityId,
                    Address = x.Address,
                    PostalCode = x.PostalCode,
                    IsActive = x.IsActive,
                    CreatedAtUtc = x.CreatedAtUtc
                })
                .ToListAsync(cancellationToken);
        }
    }
}
