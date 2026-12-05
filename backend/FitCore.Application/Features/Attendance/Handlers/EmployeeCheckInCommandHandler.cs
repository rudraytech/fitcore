using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Attendance.Commands.EmployeeCheckIn;
using FitCore.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Attendance.Handlers
{
    public class EmployeeCheckInCommandHandler : IRequestHandler<EmployeeCheckInCommand, Guid>
    {
        private readonly IApplicationDbContext _context;
        private readonly TimeProvider _timeProvider;

        public EmployeeCheckInCommandHandler(IApplicationDbContext context, TimeProvider timeProvider)
        {
            _context = context;
            _timeProvider = timeProvider;
        }

        public async Task<Guid> Handle(EmployeeCheckInCommand request, CancellationToken cancellationToken)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(x => x.ID == request.EmployeeId, cancellationToken);

            if (employee == null)
                throw new InvalidOperationException("Employee not found.");

            if (!employee.IsActive)
                throw new InvalidOperationException("Employee is inactive.");

            if (request.ScopeGymId.HasValue && employee.GymId != request.ScopeGymId.Value)
                throw new UnauthorizedAccessException("Invalid gym access.");

            if (employee.BranchId != request.BranchId)
                throw new InvalidOperationException("Employee does not belong to the selected branch.");

            if (request.ScopeBranchId.HasValue && employee.BranchId != request.ScopeBranchId.Value)
                throw new UnauthorizedAccessException("Invalid branch access.");

            var now = _timeProvider.GetUtcNow().UtcDateTime;
            var today = now.Date;

            var alreadyCheckedIn = await _context.EmployeeAttendances.AnyAsync(x => x.EmployeeId == request.EmployeeId && x.AttendanceDate == today, cancellationToken);

            if (alreadyCheckedIn)
                throw new InvalidOperationException("Employee already has an attendance record today.");

            var attendance = new EmployeeAttendance
            {
                ID = Guid.NewGuid(),
                GymId = employee.GymId,
                BranchId = employee.BranchId,
                EmployeeId = employee.ID,
                AttendanceDate = today,
                CheckInTime = now,
                Status = "Present",
                Notes = request.Notes
            };

            _context.EmployeeAttendances.Add(attendance);

            await _context.SaveChangesAsync(cancellationToken);

            return attendance.ID;

        }
    }
}
