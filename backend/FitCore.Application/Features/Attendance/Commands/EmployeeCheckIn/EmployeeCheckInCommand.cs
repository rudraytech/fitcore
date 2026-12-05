using MediatR;

namespace FitCore.Application.Features.Attendance.Commands.EmployeeCheckIn
{
    public record EmployeeCheckInCommand(Guid EmployeeId, Guid BranchId, Guid? ScopeGymId, Guid? ScopeBranchId, string? Notes) : IRequest<Guid>;
}
