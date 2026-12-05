using FitCore.Application.Common.Interfaces;
using FitCore.Application.Features.Reports.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitCore.API.Controllers
{
    [ApiController]
    [Route("api/reports")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IApplicationDbContext _context;

        public ReportsController(IMediator mediator, IApplicationDbContext context)
        {
            _mediator = mediator;
            _context = context;
        }

        private async Task<(Guid? GymId, Guid? BranchId)?> GetReportScope(
            Guid? requestedGymId,
            Guid? requestedBranchId)
        {
            if (User.IsInRole("SuperAdmin"))
            {
                if (requestedBranchId.HasValue)
                {
                    var branchExists = await _context.Branches
                        .AnyAsync(x =>
                            x.ID == requestedBranchId.Value &&
                            (!requestedGymId.HasValue ||
                             x.GymId == requestedGymId.Value));

                    if (!branchExists)
                        return null;
                }

                return (requestedGymId, requestedBranchId);
            }

            var gymClaim = User.FindFirst("gymId")?.Value;
            var branchClaim = User.FindFirst("branchId")?.Value;

            if (!Guid.TryParse(gymClaim, out var gymId))
                return null;

            Guid? branchId = null;

            if (Guid.TryParse(branchClaim, out var parsedBranchId))
                branchId = parsedBranchId;

            return (gymId, branchId);
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard(
            [FromQuery] Guid? gymId,
            [FromQuery] Guid? branchId,
            [FromQuery] DateTime? fromUtc,
            [FromQuery] DateTime? toUtc)
        {
            var scope = await GetReportScope(gymId, branchId);

            if (scope == null)
                return Forbid();

            var result = await _mediator.Send(
                new GetDashboardReportQuery(
                    scope.Value.GymId,
                    scope.Value.BranchId,
                    fromUtc,
                    toUtc));

            return Ok(result);
        }

        [HttpGet("financial")]
        public async Task<IActionResult> GetFinancial(
            [FromQuery] Guid? gymId,
            [FromQuery] Guid? branchId,
            [FromQuery] DateTime? fromUtc,
            [FromQuery] DateTime? toUtc)
        {
            var scope = await GetReportScope(gymId, branchId);

            if (scope == null)
                return Forbid();

            var result = await _mediator.Send(
                new GetFinancialReportQuery(
                    scope.Value.GymId,
                    scope.Value.BranchId,
                    fromUtc,
                    toUtc));

            return Ok(result);
        }

        [HttpGet("members")]
        public async Task<IActionResult> GetMembers(
            [FromQuery] Guid? gymId,
            [FromQuery] Guid? branchId,
            [FromQuery] DateTime? fromUtc,
            [FromQuery] DateTime? toUtc)
        {
            var scope = await GetReportScope(gymId, branchId);

            if (scope == null)
                return Forbid();

            var result = await _mediator.Send(
                new GetMemberReportQuery(
                    scope.Value.GymId,
                    scope.Value.BranchId,
                    fromUtc,
                    toUtc));

            return Ok(result);
        }

        [HttpGet("attendance")]
        public async Task<IActionResult> GetAttendance(
            [FromQuery] Guid? gymId,
            [FromQuery] Guid? branchId,
            [FromQuery] DateTime? fromUtc,
            [FromQuery] DateTime? toUtc)
        {
            var scope = await GetReportScope(gymId, branchId);

            if (scope == null)
                return Forbid();

            var result = await _mediator.Send(
                new GetAttendanceReportQuery(
                    scope.Value.GymId,
                    scope.Value.BranchId,
                    fromUtc,
                    toUtc));

            return Ok(result);
        }
    }
}
