using FitCore.Application.Features.Attendance.DTOs;
using MediatR;

namespace FitCore.Application.Features.Attendance.Queries
{
    public record GetMemberAttendanceQuery(Guid? MemberId, Guid? ScopeGymId, Guid? ScopeBranchId, DateTime? FromDate, DateTime? ToDate) : IRequest<List<AttendanceDto>>;
}
