using FitCore.Application.Features.GymGroups.DTOs;
using MediatR;

namespace FitCore.Application.Features.GymGroups.Queries
{
    public record GetGymGroupByIdQuery(Guid Id) : IRequest<GymGroupDto?>;
}
