using FitCore.Application.Features.Attendance.DTOs;
using MediatR;

namespace FitCore.Application.Features.Attendance.Queries
{
    public record GetEmployeeAttendanceQuery(Guid? EmployeeId, Guid? ScopeGymId, Guid? ScopeBranchId, DateTime? FromDate, DateTime? ToDate) : IRequest<List<AttendanceDto>>;
}
