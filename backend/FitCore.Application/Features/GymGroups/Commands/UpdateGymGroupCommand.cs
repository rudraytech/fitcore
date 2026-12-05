using FitCore.Application.Features.GymGroups.DTOs;
using MediatR;

namespace FitCore.Application.Features.GymGroups.Commands
{
    public record UpdateGymGroupCommand(Guid Id, string Name, string Code, string? Description, string? Email, string? PhoneNumber, string? Website, Guid? CountryId, Guid? StateId, Guid? CityId, string? Address, string? PostalCode) : IRequest<GymGroupDto>;
}
