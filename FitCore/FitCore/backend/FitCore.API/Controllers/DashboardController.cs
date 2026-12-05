using FitCore.Application.Features.Dashboard.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FitCore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly ISender _sender;

        public DashboardController(ISender sender)
        {
            _sender = sender;
        }
        private Guid? ClaimGuid(string claimName)
        {
            var value = User.FindFirst(claimName)?.Value;

            return Guid.TryParse(value, out var id) ? id : null;
        }

        [HttpGet("summary")]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,Receptionist")]
        public async Task<IActionResult> GetSummary(
            CancellationToken cancellationToken)
        {
            Guid? gymId = null;
            Guid? branchId = null;

            if (!User.IsInRole("SuperAdmin"))
            {
                gymId = ClaimGuid("gymId");

                if (!gymId.HasValue)
                    return Forbid();

                if (User.IsInRole("BranchAdmin") ||
                    User.IsInRole("Receptionist"))
                {
                    branchId = ClaimGuid("branchId");

                    if (!branchId.HasValue)
                        return Forbid();
                }
                else if (!User.IsInRole("Admin"))
                {
                    return Forbid();
                }
            }

            var result = await _sender.Send(
                new GetDashboardSummaryQuery(gymId, branchId),
                cancellationToken);

            return Ok(result);
        }
    }
}
