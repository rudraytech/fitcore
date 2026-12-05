using MediatR;

namespace FitCore.Application.Features.Attendance.Commands.MemberCheckIn
{
    public record MemberCheckInCommand(Guid MemberId, Guid BranchId, Guid? ScopeGymId, Guid? ScopeBranchId, string? Notes) : IRequest<Guid>;
}
