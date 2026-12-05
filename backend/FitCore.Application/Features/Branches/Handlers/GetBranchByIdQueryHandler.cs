using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Branches.DTOs;
using FitCore.Application.Features.Branches.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Branches.Handlers
{
    public class GetBranchByIdQueryHandler : IRequestHandler<GetBranchByIdQuery, BranchDto?>
    {
        private readonly IApplicationDbContext _context;

        public GetBranchByIdQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BranchDto?> Handle(GetBranchByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Branches.AsNoTracking().Where(x => x.ID == request.Id).Select(x => new BranchDto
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
            }).FirstOrDefaultAsync(cancellationToken);
        }
    }
}
