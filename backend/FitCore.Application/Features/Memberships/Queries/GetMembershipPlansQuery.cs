using FitCore.Application.Features.Memberships.DTOs;
using MediatR;

namespace FitCore.Application.Features.Memberships.Queries
{
    public record GetMembershipPlansQuery(
        Guid? GymId,
        Guid? BranchId,
        bool IncludeInactive,
        Guid? ScopeGymId,
        Guid? ScopeBranchId
    ) : IRequest<List<MembershipPlanDto>>;
}
