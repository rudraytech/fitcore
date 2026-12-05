using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Attendance.DTOs;
using FitCore.Application.Features.Attendance.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Attendance.Handlers
{
    public class GetMemberAttendanceQueryHandler : IRequestHandler<GetMemberAttendanceQuery, List<AttendanceDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetMemberAttendanceQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AttendanceDto>> Handle(GetMemberAttendanceQuery request, CancellationToken cancellationToken)
        {
            var query = _context.MemberAttendances.AsNoTracking().Include(x => x.Member).AsQueryable();

            if (request.ScopeGymId.HasValue)
                query = query.Where(x => x.GymId == request.ScopeGymId.Value);

            if (request.ScopeBranchId.HasValue)
                query = query.Where(x => x.BranchId == request.ScopeBranchId.Value);

            if (request.MemberId.HasValue)
                query = query.Where(x => x.MemberId == request.MemberId.Value);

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
                    PersonId = x.MemberId,
                    PersonName = x.Member!.FirstName + " " + x.Member!.LastName,
                    PersonCode = x.Member!.MemberNumber,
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
