using FitCore.Application.Features.Branches.DTOs;
using MediatR;

namespace FitCore.Application.Features.Branches.Queries
{
    public record GetBranchByIdQuery(Guid Id) : IRequest<BranchDto?>;
}
