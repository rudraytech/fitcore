using FitCore.Application.Features.Branches.DTOs;
using FitCore.Domain.Entities;
using MediatR;

namespace FitCore.Application.Features.Branches.Commands
{
    public record CreateBranchCommand(Guid GymId, string Name, string Code, string? Description, string? Email, string? PhoneNumber, Guid? CountryId, Guid? StateId, Guid? CityId, string? Address, Guid? PostalCodeId) : IRequest<BranchDto>;
}
