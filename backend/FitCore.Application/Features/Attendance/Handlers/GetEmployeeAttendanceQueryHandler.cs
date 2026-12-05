using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Attendance.DTOs;
using FitCore.Application.Features.Attendance.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Attendance.Handlers
{
    public class GetEmployeeAttendanceQueryHandler : IRequestHandler<GetEmployeeAttendanceQuery, List<AttendanceDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetEmployeeAttendanceQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AttendanceDto>> Handle(GetEmployeeAttendanceQuery request, CancellationToken cancellationToken)
        {
            var query = _context.EmployeeAttendances.AsNoTracking().Include(x => x.Employee).AsQueryable();

            if (request.ScopeGymId.HasValue)
                query = query.Where(x => x.GymId == request.ScopeGymId.Value);

            if (request.ScopeBranchId.HasValue)
                query = query.Where(x => x.BranchId == request.ScopeBranchId.Value);

            if (request.EmployeeId.HasValue)
                query = query.Where(x => x.EmployeeId == request.EmployeeId.Value);

            if (request.FromDate.HasValue)
            {
                var from = request.FromDate.Value.Date;
                query = query.Where(x => x.AttendanceDate >= from);
            }

            if (request.ToDate.HasValue)
            {
                var toExclusive = request.ToDate.Value.Date.AddDays(1);
                query = query.Where(x => x.AttendanceDate < toExclusive);
            }

            return await query.OrderByDescending(x => x.AttendanceDate).ThenByDescending(x => x.CheckInTime).Select(x => new AttendanceDto
                {
                    Id = x.ID,
                    PersonId = x.EmployeeId,
                    PersonName = x.Employee!.FirstName + " " +
                                 x.Employee!.LastName,
                    PersonCode = x.Employee!.EmployeeCode,
                    GymId = x.GymId,
                    BranchId = x.BranchId,
                    AttendanceDate = x.AttendanceDate,
                    CheckInTime = x.CheckInTime,
                    CheckOutTime = x.CheckOutTime,
                    Status = x.Status,
                    Notes = x.Notes
                }).ToListAsync(cancellationToken);
        }
    }
}
