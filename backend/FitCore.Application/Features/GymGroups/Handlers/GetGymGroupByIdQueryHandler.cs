using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.GymGroups.DTOs;
using FitCore.Application.Features.GymGroups.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.GymGroups.Handlers
{
    public class GetGymGroupByIdQueryHandler : IRequestHandler<GetGymGroupByIdQuery, GymGroupDto?>
    {
        private readonly IApplicationDbContext _context;

        public GetGymGroupByIdQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<GymGroupDto?> Handle(GetGymGroupByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Gyms.AsNoTracking().Where(x => x.ID == request.Id).Select(x => new GymGroupDto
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
                IsActive = x.IsDeleted,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
