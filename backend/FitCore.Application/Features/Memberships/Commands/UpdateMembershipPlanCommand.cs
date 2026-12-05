using MediatR;

namespace FitCore.Application.Features.Memberships.Commands
{
    public record UpdateMembershipPlanCommand(
        Guid Id,
        Guid? BranchId,
        string Name,
        string Code,
        string? Description,
        int DurationInDays,
        decimal Price,
        decimal RegistrationFee,
        decimal TaxPercentage,
        Guid? ScopeGymId,
        Guid? ScopeBranchId
    ) : IRequest<bool>;
}
