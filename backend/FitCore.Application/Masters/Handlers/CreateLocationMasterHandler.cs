using FitCore.Application.Common.Interfaces;
using FitCore.Application.Masters.Commands;
using FitCore.Application.Masters.Dtos;
using FitCore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Masters.Handlers
{
    public class CreateLocationMasterHandler : IRequestHandler<CreateLocationMasterCommand, LocationMasterDto>
    {
        private readonly IApplicationDbContext _context;

        public CreateLocationMasterHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<LocationMasterDto> Handle(CreateLocationMasterCommand request, CancellationToken cancellationToken)
        {
            switch (request.Type)
            {
                case LocationMasterType.Country:
                    {
                        var name = Required(request.Name, "Country name");
                        var iso2 = Required(request.Iso2Code, "ISO2 code").ToUpperInvariant();
                        var iso3 = Required(request.Iso3Code, "ISO3 code").ToUpperInvariant();

                        var exists = await _context.Countries.AnyAsync(
                            x => x.Iso2Code == iso2 || x.Name == name,
                            cancellationToken);

                        if (exists)
                            throw new InvalidOperationException(
                                "Country name or ISO2 code already exists.");

                        var country = new Country
                        {
                            ID = Guid.NewGuid(),
                            Name = name,
                            Iso2Code = iso2,
                            Iso3Code = iso3,
                            PhoneCode = request.PhoneCode ?? string.Empty,
                            IsActive = true
                        };

                        _context.Countries.Add(country);
                        await _context.SaveChangesAsync(cancellationToken);

                        return new LocationMasterDto
                        {
                            Id = country.ID,
                            Name = country.Name,
                            Iso2Code = country.Iso2Code,
                            Iso3Code = country.Iso3Code,
                            PhoneCode = country.PhoneCode
                        };
                    }

                case LocationMasterType.State:
                    {
                        var name = Required(request.Name, "State name");
                        var parentId = RequiredParent(request.ParentId, "Country");

                        if (!await _context.Countries.AnyAsync(
                            x => x.ID == parentId && x.IsActive,
                            cancellationToken))
                            throw new KeyNotFoundException("Country not found.");

                        var exists = await _context.States.AnyAsync(
                            x => x.CountryId == parentId && x.Name == name,
                            cancellationToken);

                        if (exists)
                            throw new InvalidOperationException(
                                "This state already exists in the selected country.");

                        var state = new State
                        {
                            ID = Guid.NewGuid(),
                            CountryId = parentId,
                            Name = name,
                            Code = request.Code ?? string.Empty,
                            IsActive = true
                        };

                        _context.States.Add(state);
                        await _context.SaveChangesAsync(cancellationToken);

                        return new LocationMasterDto
                        {
                            Id = state.ID,
                            ParentId = state.CountryId,
                            Name = state.Name,
                            Code = state.Code
                        };
                    }

                case LocationMasterType.City:
                    {
                        var name = Required(request.Name, "City name");
                        var parentId = RequiredParent(request.ParentId, "State");

                        if (!await _context.States.AnyAsync(
                            x => x.ID == parentId && x.IsActive,
                            cancellationToken))
                            throw new KeyNotFoundException("State not found.");

                        var exists = await _context.Cities.AnyAsync(
                            x => x.StateId == parentId && x.Name == name,
                            cancellationToken);

                        if (exists)
                            throw new InvalidOperationException(
                                "This city already exists in the selected state.");

                        var city = new City
                        {
                            ID = Guid.NewGuid(),
                            StateId = parentId,
                            Name = name,
                            IsActive = true
                        };

                        _context.Cities.Add(city);
                        await _context.SaveChangesAsync(cancellationToken);

                        return new LocationMasterDto
                        {
                            Id = city.ID,
                            ParentId = city.StateId,
                            Name = city.Name
                        };
                    }

                case LocationMasterType.PostalCode:
                    {
                        var code = Required(request.Code, "Postal code");
                        var parentId = RequiredParent(request.ParentId, "City");

                        if (!await _context.Cities.AnyAsync(
                            x => x.ID == parentId && x.IsActive,
                            cancellationToken))
                            throw new KeyNotFoundException("City not found.");

                        var exists = await _context.PostalCodes.AnyAsync(
                            x => x.CityId == parentId && x.Code == code,
                            cancellationToken);

                        if (exists)
                            throw new InvalidOperationException(
                                "This postal code already exists in the selected city.");

                        var postalCode = new PostalCode
                        {
                            ID = Guid.NewGuid(),
                            CityId = parentId,
                            Code = code,
                            IsActive = true
                        };

                        _context.PostalCodes.Add(postalCode);
                        await _context.SaveChangesAsync(cancellationToken);

                        return new LocationMasterDto
                        {
                            Id = postalCode.ID,
                            ParentId = postalCode.CityId,
                            Name = postalCode.Code,
                            Code = postalCode.Code
                        };
                    }

                default:
                    throw new ArgumentOutOfRangeException(nameof(request.Type));
            }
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
