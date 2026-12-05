using MediatR;

namespace FitCore.Application.Features.Attendance.Commands.MemberCheckOut
{
    public record MemberCheckOutCommand(Guid MemberId, Guid? ScopeGymId, Guid? ScopeBranchId) : IRequest<bool>;
}
