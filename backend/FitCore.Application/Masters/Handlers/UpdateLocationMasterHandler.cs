using FitCore.Application.Common.Interfaces;
using FitCore.Application.Masters.Commands;
using FitCore.Application.Masters.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Masters.Handlers
{
    public class UpdateLocationMasterHandler : IRequestHandler<UpdateLocationMasterCommand, LocationMasterDto>
    {
        private readonly IApplicationDbContext _applicationDbContext;

        public UpdateLocationMasterHandler(IApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public async Task<LocationMasterDto> Handle(UpdateLocationMasterCommand request, CancellationToken cancellationToken)
        {
            switch (request.Type)
            {
                case LocationMasterType.Country:
                    {
                        var entity = await _applicationDbContext.Countries
                            .FirstOrDefaultAsync(x => x.ID == request.Id,
                                cancellationToken)
                            ?? throw new KeyNotFoundException("Country not found.");

                        var name = Required(request.Name, "Country name");
                        var iso2 = Required(request.Iso2Code, "ISO2 code").ToUpperInvariant();
                        var iso3 = Required(request.Iso3Code, "ISO3 code").ToUpperInvariant();

                        if (await _applicationDbContext.Countries.AnyAsync(
                            x => x.ID != request.Id &&
                            (x.Name == name || x.Iso2Code == iso2),
                            cancellationToken))
                            throw new InvalidOperationException("Country already exists.");

                        entity.Name = name;
                        entity.Iso2Code = iso2;
                        entity.Iso3Code = iso3;
                        entity.PhoneCode = request.PhoneCode ?? string.Empty;

                        break;
                    }

                case LocationMasterType.State:
                    {
                        var entity = await _applicationDbContext.States
                            .FirstOrDefaultAsync(x => x.ID == request.Id,
                                cancellationToken)
                            ?? throw new KeyNotFoundException("State not found.");

                        var name = Required(request.Name, "State name");
                        var parentId = RequiredParent(request.ParentId, "Country");

                        if (!await _applicationDbContext.Countries.AnyAsync(
                            x => x.ID == parentId && x.IsActive,
                            cancellationToken))
                            throw new KeyNotFoundException("Country not found.");

                        if (await _applicationDbContext.States.AnyAsync(
                            x => x.ID != request.Id &&
                            x.CountryId == parentId && x.Name == name,
                            cancellationToken))
                            throw new InvalidOperationException("State already exists.");

                        entity.Name = name;
                        entity.CountryId = parentId;
                        entity.Code = request.Code ?? string.Empty;

                        break;
                    }

                case LocationMasterType.City:
                    {
                        var entity = await _applicationDbContext.Cities
                            .FirstOrDefaultAsync(x => x.ID == request.Id,
                                cancellationToken)
                            ?? throw new KeyNotFoundException("City not found.");

                        var name = Required(request.Name, "City name");
                        var parentId = RequiredParent(request.ParentId, "State");

                        if (!await _applicationDbContext.States.AnyAsync(
                            x => x.ID == parentId && x.IsActive,
                            cancellationToken))
                            throw new KeyNotFoundException("State not found.");

                        if (await _applicationDbContext.Cities.AnyAsync(
                            x => x.ID != request.Id &&
                            x.StateId == parentId && x.Name == name,
                            cancellationToken))
                            throw new InvalidOperationException("City already exists.");

                        entity.Name = name;
                        entity.StateId = parentId;

                        break;
                    }

                case LocationMasterType.PostalCode:
                    {
                        var entity = await _applicationDbContext.PostalCodes
                            .FirstOrDefaultAsync(x => x.ID == request.Id,
                                cancellationToken)
                            ?? throw new KeyNotFoundException("Postal code not found.");

                        var code = Required(request.Code, "Postal code");
                        var parentId = RequiredParent(request.ParentId, "City");

                        if (!await _applicationDbContext.Cities.AnyAsync(
                            x => x.ID == parentId && x.IsActive,
                            cancellationToken))
                            throw new KeyNotFoundException("City not found.");

                        if (await _applicationDbContext.PostalCodes.AnyAsync(
                            x => x.ID != request.Id &&
                            x.CityId == parentId && x.Code == code,
                            cancellationToken))
                            throw new InvalidOperationException("Postal code already exists.");

                        entity.Code = code;
                        entity.CityId = parentId;

                        break;
                    }

                default:
                    throw new ArgumentOutOfRangeException(nameof(request.Type));
            }

            await _applicationDbContext.SaveChangesAsync(cancellationToken);

            return new LocationMasterDto
            {
                Id = request.Id,
                ParentId = request.ParentId,
                Name = request.Type == LocationMasterType.PostalCode
                    ? request.Code ?? string.Empty
                    : request.Name ?? string.Empty,
                Code = request.Code,
                Iso2Code = request.Iso2Code,
                Iso3Code = request.Iso3Code,
                PhoneCode = request.PhoneCode
            };
        }
        private static string Required(string? value, string field)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{field} is required.");

            return value.Trim();
        }

        private static Guid RequiredParent(Guid? id, string parent)
        {
            if (!id.HasValue || id.Value == Guid.Empty)
                throw new ArgumentException($"{parent} ID is required.");

            return id.Value;
        }
    }
}
