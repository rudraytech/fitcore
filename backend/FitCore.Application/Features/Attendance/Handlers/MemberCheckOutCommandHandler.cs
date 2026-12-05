using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Attendance.Commands.MemberCheckOut;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Attendance.Handlers
{
    public class MemberCheckOutCommandHandler : IRequestHandler<MemberCheckOutCommand, bool>
    {
        private readonly IApplicationDbContext _context;
        private readonly TimeProvider _timeProvider;

        public MemberCheckOutCommandHandler(IApplicationDbContext context, TimeProvider timeProvider)
        {
            _context = context;
            _timeProvider = timeProvider;
        }

        public async Task<bool> Handle(MemberCheckOutCommand request, CancellationToken cancellationToken)
        {
            var member = await _context.Members.FirstOrDefaultAsync(x => x.ID == request.MemberId, cancellationToken);

            if (member == null)
                throw new InvalidOperationException("Member not found.");

            if (request.ScopeGymId.HasValue && member.GymId != request.ScopeGymId.Value)
                throw new UnauthorizedAccessException("Invalid gym access.");

            if (request.ScopeBranchId.HasValue && member.BranchId != request.ScopeBranchId.Value)
                throw new UnauthorizedAccessException("Invalid branch access.");

            var today = _timeProvider.GetUtcNow().UtcDateTime.Date;

            var attendance = await _context.MemberAttendances.FirstOrDefaultAsync(x => x.MemberId == request.MemberId && x.AttendanceDate == today, cancellationToken);

            if (attendance == null)
                throw new InvalidOperationException("No attendance record found for today.");

            if (attendance.CheckOutTime.HasValue)
                throw new InvalidOperationException("Member has already checked out.");

            attendance.CheckOutTime = _timeProvider.GetUtcNow().UtcDateTime;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
