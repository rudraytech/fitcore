using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.GymGroups.DTOs;
using FitCore.Application.Features.GymGroups.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.GymGroups.Handlers
{
    public class GetGymGroupsQueryHandler : IRequestHandler<GetGymGroupsQuery, List<GymGroupDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetGymGroupsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<GymGroupDto>> Handle(GetGymGroupsQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Gyms.AsQueryable();

            if (!request.IncludeInactive)
                query = query.Where(x => !x.IsDeleted);

            // Restrict users to their associated Gym Group.
            if (request.GymId.HasValue)
            {
                query = query.Where(x => x.ID == request.GymId.Value);
            }

            return await query.OrderBy(x => x.Name)
                .Select(x => new GymGroupDto
                {
                    Id = x.ID,
                    Name = x.Name,
                    Code = x.Code!,
                    Description = x.Description,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    Website = x.Website,
                    CountryId = x.CountryId,
                    StateId = x.StateId,
                    CityId = x.CityId,
                    Address = x.Address,
                    PostalCode = x.PostalCode,
                    IsActive = !x.IsDeleted,
                    CreatedAtUtc = x.CreatedAtUtc
                })
                .ToListAsync(cancellationToken);
        }
    }
}
