using FitCore.Application.Common.Interfaces;
using FitCore.Application.Masters.Dtos;
using FitCore.Application.Masters.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Masters.Handlers
{
    public class GetLocationMastersHandler : IRequestHandler<GetLocationMastersQuery, List<LocationMasterDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetLocationMastersHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<LocationMasterDto>> Handle(GetLocationMastersQuery request, CancellationToken cancellationToken)
        {
            switch (request.Type)
            {
                case LocationMasterType.Country:
                    return await _context.Countries
                        .Where(x => x.IsActive &&
                            (!request.Id.HasValue || x.ID == request.Id))
                        .OrderBy(x => x.Name)
                        .Select(x => new LocationMasterDto
                        {
                            Id = x.ID,
                            Name = x.Name,
                            Iso2Code = x.Iso2Code,
                            Iso3Code = x.Iso3Code,
                            PhoneCode = x.PhoneCode
                        })
                        .ToListAsync(cancellationToken);

                case LocationMasterType.State:
                    return await _context.States
                        .Where(x => x.IsActive &&
                            (!request.Id.HasValue || x.ID == request.Id) &&
                            (!request.ParentId.HasValue ||
                                x.CountryId == request.ParentId))
                        .OrderBy(x => x.Name)
                        .Select(x => new LocationMasterDto
                        {
                            Id = x.ID,
                            ParentId = x.CountryId,
                            Name = x.Name,
                            Code = x.Code
                        })
                        .ToListAsync(cancellationToken);

                case LocationMasterType.City:
                    return await _context.Cities
                        .Where(x => x.IsActive &&
                            (!request.Id.HasValue || x.ID == request.Id) &&
                            (!request.ParentId.HasValue ||
                                x.StateId == request.ParentId))
                        .OrderBy(x => x.Name)
                        .Select(x => new LocationMasterDto
                        {
                            Id = x.ID,
                            ParentId = x.StateId,
                            Name = x.Name
                        })
                        .ToListAsync(cancellationToken);

                case LocationMasterType.PostalCode:
                    return await _context.PostalCodes
                        .Where(x => x.IsActive &&
                            (!request.Id.HasValue || x.ID == request.Id) &&
                            (!request.ParentId.HasValue ||
                                x.CityId == request.ParentId))
                        .OrderBy(x => x.Code)
                        .Select(x => new LocationMasterDto
                        {
                            Id = x.ID,
                            ParentId = x.CityId,
                            Name = x.Code,
                            Code = x.Code
                        })
                        .ToListAsync(cancellationToken);

                default:
                    throw new ArgumentOutOfRangeException(nameof(request.Type));
            }
        }
    }
}
