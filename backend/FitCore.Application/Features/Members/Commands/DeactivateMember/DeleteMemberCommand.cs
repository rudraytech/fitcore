using MediatR;

namespace FitCore.Application.Features.Members.Commands.DeactivateMember
{
    public record DeleteMemberCommand(
        Guid Id,
        Guid GymId,
        Guid? BranchId
    ) : IRequest<bool>;
}
