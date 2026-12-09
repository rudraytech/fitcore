using FitCore.Application.Features.GymGroups.Commands;
using FitCore.Application.Features.GymGroups.DTOs;
using FitCore.Application.Features.GymGroups.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitCore.API.Controllers
{
    [ApiController]
    [Route("api/gym-groups")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class GymGroupsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GymGroupsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(List<GymGroupDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<GymGroupDto>>> GetAll([FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            var isSuperAdmin = User.IsInRole("SuperAdmin");

            Guid? gymId = null;

            if (!isSuperAdmin)
            {
                var gymIdClaim = User.FindFirst("gymId")?.Value;

                if (!Guid.TryParse(gymIdClaim, out var parsedGymId))
                    return Forbid();

                gymId = parsedGymId;
            }
            var result = await _mediator.Send(new GetGymGroupsQuery(includeInactive, gymId), cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetGymGroupByIdQuery(id), cancellationToken);

            if (result == null)
                return NotFound(new { message = "Gym group not found." });

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateGymGroupCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateGymGroupCommand command, CancellationToken cancellationToken)
        {
            if (id != command.Id)
                return BadRequest(new { message = "Route ID and request ID do not match." });

            var result = await _mediator.Send(command, cancellationToken);

            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteGymGroupCommand(id), cancellationToken);

            return Ok(new { message = "Gym group deactivated successfully." });
        }

    }
}
