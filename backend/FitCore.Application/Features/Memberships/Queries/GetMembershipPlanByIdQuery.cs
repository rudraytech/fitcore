using FitCore.Application.Features.Memberships.DTOs;
using MediatR;

namespace FitCore.Application.Features.Memberships.Queries
{
    public record GetMembershipPlanByIdQuery(Guid Id, Guid? ScopeGymId, Guid? ScopeBranchId) : IRequest<MembershipPlanDto?>;
}
