using MediatR;

namespace FitCore.Application.Features.Users.Commands
{
    public record SetUserActiveCommand(Guid Id, bool IsActive, Guid? GymId, Guid? BranchId, bool IsSuperAdmin) : IRequest<bool>;
}
