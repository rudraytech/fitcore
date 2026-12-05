using FitCore.Application.Features.Branches.DTOs;
using MediatR;

namespace FitCore.Application.Features.Branches.Queries
{
    public record GetBranchesQuery(Guid? GymId = null, bool IncludeInactive = false) : IRequest<List<BranchDto>>;
}
