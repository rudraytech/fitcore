using FitCore.Application.Features.Users.Commands;
using FitCore.Application.Features.Users.DTOs;
using FitCore.Application.Features.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitCore.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }
        private bool IsSuperAdmin => User.IsInRole("SuperAdmin");

        private bool TryGetAdminScope(out Guid gymId, out Guid branchId)
        {
            gymId = Guid.Empty;
            branchId = Guid.Empty;

            return Guid.TryParse(User.FindFirst("gymId")?.Value, out gymId) && Guid.TryParse(User.FindFirst("branchId")?.Value, out branchId);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            Guid? gymId = null;
            Guid? branchId = null;

            if (!IsSuperAdmin)
            {
                if (!TryGetAdminScope(out var adminGymId, out var adminBranchId))
                    return Forbid();

                gymId = adminGymId;
                branchId = adminBranchId;
            }

            var result = await _mediator.Send(new GetUsersQuery(gymId, branchId, includeInactive), cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var user = await _mediator.Send(new GetUserByIdQuery(id), cancellationToken);
            if (user == null)
                return NotFound(new { message = "User not found." });

            if (!IsSuperAdmin)
            {
                if (!TryGetAdminScope(out var gymId, out var branchId))
                    return Forbid();

                if (user.GymId != gymId || user.BranchId != branchId)
                    return Forbid();
            }

            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
        {
            Guid? gymId;
            Guid? branchId;

            if (IsSuperAdmin)
            {
                gymId = request.GymId;
                branchId = request.BranchId;
            }
            else
            {
                if (!TryGetAdminScope(out var adminGymId, out var adminBranchId))
                    return Forbid();

                // Admin cannot create another Admin or SuperAdmin.
                var allowedRoles = new[]
                {
                "Receptionist",
                "Trainer",
                "Member",
                "Accountant"
            };

                if (!allowedRoles.Contains(request.Role, StringComparer.OrdinalIgnoreCase))
                {
                    return Forbid();
                }

                gymId = adminGymId;
                branchId = adminBranchId;
            }

            if (!gymId.HasValue || !branchId.HasValue)
            {
                return BadRequest(new
                {
                    message = "GymId and BranchId are required."
                });
            }

            var result = await _mediator.Send(new CreateUserCommand(request, gymId, branchId), cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
        {
            Guid? gymId = null;
            Guid? branchId = null;

            if (!IsSuperAdmin)
            {
                if (!TryGetAdminScope(out var adminGymId, out var adminBranchId))
                    return Forbid();

                var allowedRoles = new[]
                {
                "Receptionist",
                "Trainer",
                "Member",
                "Accountant"
            };

                if (!allowedRoles.Contains(request.Role, StringComparer.OrdinalIgnoreCase))
                {
                    return Forbid();
                }

                gymId = adminGymId;
                branchId = adminBranchId;
            }

            var result = await _mediator.Send(new UpdateUserCommand(id, request, gymId, branchId, IsSuperAdmin), cancellationToken);

            return Ok(result);
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> SetStatus(Guid id, [FromQuery] bool isActive, CancellationToken cancellationToken)
        {
            Guid? gymId = null;
            Guid? branchId = null;

            if (!IsSuperAdmin)
            {
                if (!TryGetAdminScope(out var adminGymId, out var adminBranchId))
                    return Forbid();

                gymId = adminGymId;
                branchId = adminBranchId;
            }

            await _mediator.Send(new SetUserActiveCommand(id, isActive, gymId, branchId, IsSuperAdmin), cancellationToken);

            return Ok(new
            {
                message = isActive ? "User activated successfully." : "User deactivated successfully."
            });
        }
    }
}
