using MediatR;

namespace FitCore.Application.Features.Attendance.Commands.EmployeeCheckOut
{
    public record EmployeeCheckOutCommand(Guid EmployeeId, Guid? ScopeGymId, Guid? ScopeBranchId) : IRequest<bool>;
}
