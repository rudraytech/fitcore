using FitCore.Application.Masters.Dtos;
using MediatR;

namespace FitCore.Application.Masters.Commands
{
    public record UpdateLocationMasterCommand(Guid Id, LocationMasterType Type, string? Name, Guid? ParentId = null, string? Code = null, string? Iso2Code = null, string? Iso3Code = null, string? PhoneCode = null ) : IRequest<LocationMasterDto>;
}
