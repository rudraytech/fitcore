using FitCore.Application.Features.Employees.Commands;
using FitCore.Application.Features.Employees.Dtos;
using FitCore.Application.Features.Employees.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitCore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly ISender _sender;

        public EmployeesController(ISender sender)
        {
            _sender = sender;
        }

        private Guid? ClaimGuid(string claimName)
        {
            var value = User.FindFirst(claimName)?.Value;

            return Guid.TryParse(value, out var id) ? id : null;
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin")]
        [ProducesResponseType(typeof(List<EmployeeDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEmployees([FromQuery] bool includeInactive = false, [FromQuery] Guid? gymId = null, [FromQuery] Guid? branchId = null, CancellationToken cancellationToken = default)
        {
            if (User.IsInRole("Admin"))
            {
                gymId = ClaimGuid("gymId");
                branchId = null;

                if (!gymId.HasValue)
                    return Forbid();
            }
            else if (User.IsInRole("BranchAdmin"))
            {
                gymId = ClaimGuid("gymId");
                branchId = ClaimGuid("branchId");

                if (!gymId.HasValue || !branchId.HasValue)
                    return Forbid();
            }

            var result = await _sender.Send(new GetEmployeesQuery(includeInactive, gymId, branchId), cancellationToken);

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin")]
        public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeCommand command, CancellationToken cancellationToken)
        {
            if (User.IsInRole("Admin"))
            {
                var gymId = ClaimGuid("gymId");

                if (!gymId.HasValue)
                    return Forbid();

                command = command with { GymId = gymId.Value };
            }
            else if (User.IsInRole("BranchAdmin"))
            {
                var gymId = ClaimGuid("gymId");
                var branchId = ClaimGuid("branchId");

                if (!gymId.HasValue || !branchId.HasValue)
                    return Forbid();

                command = command with
                {
                    GymId = gymId.Value,
                    BranchId = branchId.Value
                };
            }

            var result = await _sender.Send(command, cancellationToken);

            return CreatedAtAction(nameof(GetEmployees), new { gymId = result.GymId }, result);
        }
    }
}
