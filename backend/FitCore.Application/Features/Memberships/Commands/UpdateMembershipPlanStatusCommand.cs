using MediatR;

namespace FitCore.Application.Features.Memberships.Commands
{
    public record UpdateMembershipPlanStatusCommand(
        Guid Id,
        bool IsActive,
        Guid? ScopeGymId,
        Guid? ScopeBranchId
    ) : IRequest<bool>;
}
