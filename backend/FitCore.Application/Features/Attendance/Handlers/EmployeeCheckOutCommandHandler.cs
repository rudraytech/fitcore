using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Attendance.Commands.EmployeeCheckOut;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitCore.Application.Features.Attendance.Handlers
{
    public class EmployeeCheckOutCommandHandler : IRequestHandler<EmployeeCheckOutCommand, bool>
    {
        private readonly IApplicationDbContext _context;
        private readonly TimeProvider _timeProvider;

        public EmployeeCheckOutCommandHandler(IApplicationDbContext context, TimeProvider timeProvider)
        {
            _context = context;
            _timeProvider = timeProvider;
        }

        public async Task<bool> Handle(EmployeeCheckOutCommand request, CancellationToken cancellationToken)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(x => x.ID == request.EmployeeId, cancellationToken);

            if (employee == null)
                throw new InvalidOperationException("Employee not found.");

            if (request.ScopeGymId.HasValue && employee.GymId != request.ScopeGymId.Value)
                throw new UnauthorizedAccessException("Invalid gym access.");

            if (request.ScopeBranchId.HasValue && employee.BranchId != request.ScopeBranchId.Value)
                throw new UnauthorizedAccessException("Invalid branch access.");

            var today = _timeProvider.GetUtcNow().UtcDateTime.Date;

            var attendance = await _context.EmployeeAttendances.FirstOrDefaultAsync(x => x.EmployeeId == request.EmployeeId && x.AttendanceDate == today, cancellationToken);

            if (attendance == null)
                throw new InvalidOperationException("No attendance record found for today.");

            if (attendance.CheckOutTime.HasValue)
                throw new InvalidOperationException("Employee has already checked out.");

            attendance.CheckOutTime = _timeProvider.GetUtcNow().UtcDateTime;

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
