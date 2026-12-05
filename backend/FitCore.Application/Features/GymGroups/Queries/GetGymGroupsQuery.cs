using FitCore.Application.Features.GymGroups.DTOs;
using MediatR;

namespace FitCore.Application.Features.GymGroups.Queries
{
    public record GetGymGroupsQuery(bool IncludeInactive = false) : IRequest<List<GymGroupDto>>;
}
