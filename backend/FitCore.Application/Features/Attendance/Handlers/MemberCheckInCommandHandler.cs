using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Attendance.Commands.MemberCheckIn;
using FitCore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Attendance.Handlers
{
    public class MemberCheckInCommandHandler : IRequestHandler<MemberCheckInCommand, Guid>
    {
        private readonly IApplicationDbContext _context;
        private readonly TimeProvider _timeProvider;

        public MemberCheckInCommandHandler(IApplicationDbContext context, TimeProvider timeProvider)
        {
            _context = context;
            _timeProvider = timeProvider;
        }

        public async Task<Guid> Handle(MemberCheckInCommand request, CancellationToken cancellationToken)
        {
            var member = await _context.Members.FirstOrDefaultAsync(x => x.ID == request.MemberId, cancellationToken);

            if (member == null)
                throw new InvalidOperationException("Member not found.");

            if (!member.IsActive)
                throw new InvalidOperationException("Member is inactive.");

            if (member.GymId != (request.ScopeGymId ?? member.GymId))
                throw new UnauthorizedAccessException("You cannot access this member's gym.");

            if (member.BranchId != request.BranchId)
                throw new InvalidOperationException("Member does not belong to the selected branch.");

            if (request.ScopeBranchId.HasValue && member.BranchId != request.ScopeBranchId.Value)
                throw new UnauthorizedAccessException("You cannot access this branch.");

            var now = _timeProvider.GetUtcNow().UtcDateTime;
            var today = now.Date;

            var alreadyCheckedIn = await _context.MemberAttendances.AnyAsync(x => x.MemberId == request.MemberId && x.AttendanceDate == today, cancellationToken);

            if (alreadyCheckedIn)
                throw new InvalidOperationException("Member already has an attendance record today.");

            var attendance = new MemberAttendance
            {
                ID = Guid.NewGuid(),
                GymId = member.GymId,
                BranchId = member.BranchId,
                MemberId = member.ID,
                AttendanceDate = today,
                CheckInTime = now,
                Status = "Present",
                Notes = request.Notes
            };

            _context.MemberAttendances.Add(attendance);

            await _context.SaveChangesAsync(cancellationToken);

            return attendance.ID;
        }
    }
}
