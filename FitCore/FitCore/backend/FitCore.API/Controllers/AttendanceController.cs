using FitCore.Application.Features.Attendance.Commands.EmployeeCheckIn;
using FitCore.Application.Features.Attendance.Commands.EmployeeCheckOut;
using FitCore.Application.Features.Attendance.Commands.MemberCheckIn;
using FitCore.Application.Features.Attendance.Commands.MemberCheckOut;
using FitCore.Application.Features.Attendance.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitCore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AttendanceController(IMediator mediator)
        {
            _mediator = mediator;
        }
        // MEMBER CHECK-IN
        [HttpPost("members/check-in")]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,Receptionist")]
        public async Task<IActionResult> MemberCheckIn([FromBody] CheckInRequest request, CancellationToken cancellationToken)
        {
            var command = new MemberCheckInCommand(
                request.PersonId,
                ResolveBranchId(request.BranchId),
                GetClaimGuid("gymId"),
                GetClaimGuid("branchId"),
                request.Notes
            );

            var id = await _mediator.Send(command, cancellationToken);

            return Ok(new
            {
                success = true,
                message = "Member checked in successfully.",
                id
            });
        }

        // MEMBER CHECK-OUT
        [HttpPost("members/check-out")]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,Receptionist")]
        public async Task<IActionResult> MemberCheckOut(
            [FromBody] CheckOutRequest request,
            CancellationToken cancellationToken)
        {
            var command = new MemberCheckOutCommand(
                request.PersonId,
                GetClaimGuid("gymId"),
                GetClaimGuid("branchId")
            );

            await _mediator.Send(command, cancellationToken);

            return Ok(new
            {
                success = true,
                message = "Member checked out successfully."
            });
        }

        // MEMBER ATTENDANCE HISTORY
        [HttpGet("members")]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,Receptionist")]
        public async Task<IActionResult> GetMemberAttendance(
            [FromQuery] Guid? memberId,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            CancellationToken cancellationToken)
        {
            var query = new GetMemberAttendanceQuery(
                memberId,
                GetClaimGuid("gymId"),
                GetClaimGuid("branchId"),
                fromDate,
                toDate
            );

            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result);
        }

        // EMPLOYEE CHECK-IN
        [HttpPost("employees/check-in")]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,HRManager")]
        public async Task<IActionResult> EmployeeCheckIn(
            [FromBody] CheckInRequest request,
            CancellationToken cancellationToken)
        {
            var command = new EmployeeCheckInCommand(
                request.PersonId,
                ResolveBranchId(request.BranchId),
                GetClaimGuid("gymId"),
                GetClaimGuid("branchId"),
                request.Notes
            );

            var id = await _mediator.Send(command, cancellationToken);

            return Ok(new
            {
                success = true,
                message = "Employee checked in successfully.",
                id
            });
        }

        // EMPLOYEE CHECK-OUT
        [HttpPost("employees/check-out")]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,HRManager")]
        public async Task<IActionResult> EmployeeCheckOut(
            [FromBody] CheckOutRequest request,
            CancellationToken cancellationToken)
        {
            var command = new EmployeeCheckOutCommand(
                request.PersonId,
                GetClaimGuid("gymId"),
                GetClaimGuid("branchId")
            );

            await _mediator.Send(command, cancellationToken);

            return Ok(new
            {
                success = true,
                message = "Employee checked out successfully."
            });
        }

        // EMPLOYEE ATTENDANCE HISTORY
        [HttpGet("employees")]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,HRManager")]
        public async Task<IActionResult> GetEmployeeAttendance(
            [FromQuery] Guid? employeeId,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            CancellationToken cancellationToken)
        {
            var query = new GetEmployeeAttendanceQuery(
                employeeId,
                GetClaimGuid("gymId"),
                GetClaimGuid("branchId"),
                fromDate,
                toDate
            );

            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result);
        }

        private Guid? GetClaimGuid(string claimType)
        {
            var value = User.FindFirstValue(claimType);

            return Guid.TryParse(value, out var id) ? id : null;
        }

        private Guid ResolveBranchId(Guid? requestedBranchId)
        {
            var userBranchId = GetClaimGuid("branchId");

            // Branch-scoped users must use their assigned branch.
            if (userBranchId.HasValue)
                return userBranchId.Value;

            // Gym-scoped users and SuperAdmins must select a branch.
            if (requestedBranchId.HasValue)
                return requestedBranchId.Value;

            throw new InvalidOperationException(
                "Please select a branch.");
        }
    }
    public record CheckInRequest(Guid PersonId, Guid? BranchId, string? Notes );

    public record CheckOutRequest(Guid PersonId);
}
