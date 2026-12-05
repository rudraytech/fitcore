using FitCore.Application.Features.Roles.Commands;
using FitCore.Application.Features.Roles.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FitCore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin")]

    public class RolesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RolesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetRoles(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetRolesQuery(), cancellationToken);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            return Ok(new { id = result });
        }

        [HttpGet("permissions")]
        public async Task<IActionResult> GetPermissions(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetPermissionsQuery(), cancellationToken);

            return Ok(result);
        }

        [HttpPut("{roleId:guid}/permissions")]
        public async Task<IActionResult> AssignPermissions(Guid roleId, [FromBody] List<Guid> permissionIds, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new AssignPermissionsCommand(roleId, permissionIds), cancellationToken);

            return Ok(new { success = result });
        }
        [HttpGet("{roleId:guid}/permissions")]
        public async Task<IActionResult> GetRolePermissions(Guid roleId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetRolePermissionsQuery(roleId), cancellationToken);

            return Ok(result);
        }
    }
}
