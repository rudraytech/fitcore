using FitCore.Application.Features.Members.Commands.CreateMember;
using FitCore.Application.Features.Members.Commands.DeactivateMember;
using FitCore.Application.Features.Members.Commands.UpdateMember;
using FitCore.Application.Features.Members.DTOs;
using FitCore.Application.Features.Members.Queries.GetMemberById;
using FitCore.Application.Features.Members.Queries.GetMembers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitCore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MembersController : ControllerBase
    {
        private readonly ISender _sender;

        public MembersController(ISender sender)
        {
            _sender = sender;
        }

        private Guid? ClaimGuid(string name)
        {
            var value = User.FindFirst(name)?.Value;

            return Guid.TryParse(value, out var id) ? id : null;
        }

        private bool IsSuperAdmin => User.IsInRole("SuperAdmin");
        private bool IsAdmin => User.IsInRole("Admin");
        private bool IsBranchAdmin => User.IsInRole("BranchAdmin");

        private (Guid? GymId, Guid? BranchId)? GetScope()
        {
            if (IsSuperAdmin)
                return (null, null);

            var gymId = ClaimGuid("gymId");

            if (!gymId.HasValue)
                return null;

            if (IsBranchAdmin)
            {
                var branchId = ClaimGuid("branchId");
                if (!branchId.HasValue)
                    return null;

                return (gymId, branchId);
            }

            if (IsAdmin)
                return (gymId, null);

            // Receptionist is branch-scoped.
            if (User.IsInRole("Receptionist"))
            {
                var branchId = ClaimGuid("branchId");
                if (!branchId.HasValue)
                    return null;

                return (gymId, branchId);
            }

            return null;
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,Receptionist")]
        [ProducesResponseType(typeof(List<MemberDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] bool includeInactive = false, [FromQuery] Guid? gymId = null, [FromQuery] Guid? branchId = null)
        {
            var scope = GetScope();

            if (scope == null)
                return Forbid();

            var effectiveGymId = IsSuperAdmin ? gymId : scope.Value.GymId;
            var effectiveBranchId = IsSuperAdmin ? branchId : scope.Value.BranchId;

            var result = await _sender.Send(new GetMembersQuery(includeInactive, effectiveGymId, effectiveBranchId));

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,Receptionist")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var scope = GetScope();

            if (scope == null)
                return Forbid();

            var result = await _sender.Send(new GetMemberByIdQuery(id, scope.Value.GymId, scope.Value.BranchId));

            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,Receptionist")]
        public async Task<IActionResult> Create([FromBody] CreateMemberCommand command)
        {
            var scope = GetScope();

            if (scope == null)
                return Forbid();

            if (!IsSuperAdmin)
            {
                command = command with
                {
                    GymId = scope.Value.GymId!.Value,
                    BranchId = scope.Value.BranchId ?? command.BranchId
                };
            }

            if (IsSuperAdmin && (command.GymId == Guid.Empty || command.BranchId == Guid.Empty))
                return BadRequest("Gym Group and Branch are required.");

            if (scope.Value.BranchId.HasValue &&
                command.BranchId != scope.Value.BranchId.Value)
                return Forbid();

            var result = await _sender.Send(command);

            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,Receptionist")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMemberCommand command)
        {
            if (id != command.Id)
                return BadRequest("Route ID and member ID do not match.");

            var scope = GetScope();

            if (scope == null)
                return Forbid();

            if (!IsSuperAdmin)
            {
                command = command with
                {
                    GymId = scope.Value.GymId!.Value,
                    BranchId = scope.Value.BranchId ?? command.BranchId
                };
            }

            if (scope.Value.BranchId.HasValue &&
                command.BranchId != scope.Value.BranchId.Value)
                return Forbid();

            return Ok(await _sender.Send(command));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var scope = GetScope();

            if (scope == null || !scope.Value.GymId.HasValue)
                return Forbid();

            var result = await _sender.Send(
                new DeleteMemberCommand(
                    id,
                    scope.Value.GymId.Value,
                    scope.Value.BranchId));

            return result ? NoContent() : NotFound();
        }
    }
}
