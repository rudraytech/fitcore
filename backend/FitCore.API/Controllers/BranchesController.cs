using FitCore.Application.Features.Branches.Commands;
using FitCore.Application.Features.Branches.DTOs;
using FitCore.Application.Features.Branches.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FitCore.API.Controllers
{
    [ApiController]
    [Route("api/branches")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class BranchesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BranchesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(List<BranchDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAll([FromQuery] Guid? gymId, [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            // Admin must only query their assigned gym.
            if (User.IsInRole("Admin"))
            {
                var claimGymId = User.FindFirst("gymId")?.Value;

                if (!Guid.TryParse(claimGymId, out var adminGymId))
                    return Forbid();

                if (gymId.HasValue && gymId.Value != adminGymId)
                    return Forbid();

                gymId = adminGymId;
            }

            var result = await _mediator.Send(new GetBranchesQuery(gymId, includeInactive), cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetBranchByIdQuery(id), cancellationToken);

            if (result == null)
                return NotFound(new { message = "Branch not found." });

            if (User.IsInRole("Admin"))
            {
                var claimGymId = User.FindFirst("GymId")?.Value;

                if (!Guid.TryParse(claimGymId, out var adminGymId) || result.GymId != adminGymId)
                    return Forbid();
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBranchCommand command, CancellationToken cancellationToken)
        {
            if (User.IsInRole("Admin"))
            {
                var claimGymId = User.FindFirst("GymId")?.Value;

                if (!Guid.TryParse(claimGymId, out var adminGymId) || command.GymId != adminGymId)
                    return Forbid();
            }

            var result = await _mediator.Send(command, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBranchCommand command, CancellationToken cancellationToken)
        {
            if (id != command.Id)
                return BadRequest(new { message = "Route ID and request ID do not match." });

            if (User.IsInRole("Admin"))
            {
                var claimGymId = User.FindFirst("GymId")?.Value;

                if (!Guid.TryParse(claimGymId, out var adminGymId))
                    return Forbid();

                var existing = await _mediator.Send(
                    new GetBranchByIdQuery(id), cancellationToken);

                if (existing == null)
                    return NotFound(new { message = "Branch not found." });

                if (existing.GymId != adminGymId)
                    return Forbid();
            }

            var result = await _mediator.Send(command, cancellationToken);

            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            if (User.IsInRole("Admin"))
            {
                var claimGymId = User.FindFirst("GymId")?.Value;

                if (!Guid.TryParse(claimGymId, out var adminGymId))
                    return Forbid();

                var existing = await _mediator.Send(
                    new GetBranchByIdQuery(id), cancellationToken);

                if (existing == null)
                    return NotFound(new { message = "Branch not found." });

                if (existing.GymId != adminGymId)
                    return Forbid();
            }

            await _mediator.Send(new DeleteBranchCommand(id), cancellationToken);

            return Ok(new { message = "Branch deactivated successfully." });
        }
    }
}
