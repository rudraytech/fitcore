using FitCore.Application.Features.Memberships.Commands;
using FitCore.Application.Features.Memberships.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitCore.API.Controllers
{
    [ApiController]
    [Route("api/membership-plans")]
    [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin")]
    public class MembershipPlansController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MembershipPlansController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid? gymId, [FromQuery] Guid? branchId, [FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new GetMembershipPlansQuery(gymId, branchId, includeInactive, GetClaimGuid("gymId"), GetClaimGuid("branchId")), cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetMembershipPlanByIdQuery(id, GetClaimGuid("gymId"), GetClaimGuid("branchId")), cancellationToken);

            return result is null ? NotFound() : Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMembershipPlanRequest request, CancellationToken cancellationToken)
        {
            var id = await _mediator.Send(
                new CreateMembershipPlanCommand(
                    request.GymId,
                    request.BranchId,
                    request.Name,
                    request.Code,
                    request.Description,
                    request.DurationInDays,
                    request.Price,
                    request.RegistrationFee,
                    request.TaxPercentage,
                    GetClaimGuid("gymId"),
                    GetClaimGuid("branchId")),
                cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMembershipPlanRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new UpdateMembershipPlanCommand(
                    id,
                    request.BranchId,
                    request.Name,
                    request.Code,
                    request.Description,
                    request.DurationInDays,
                    request.Price,
                    request.RegistrationFee,
                    request.TaxPercentage,
                    GetClaimGuid("gymId"),
                    GetClaimGuid("branchId")),
                cancellationToken);

            return Ok(new { success = result });
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateMembershipPlanStatusRequest request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new UpdateMembershipPlanStatusCommand(
                    id,
                    request.IsActive,
                    GetClaimGuid("gymId"),
                    GetClaimGuid("branchId")),
                cancellationToken);

            return Ok(new { success = result });
        }

        private Guid? GetClaimGuid(string claimType)
        {
            var value = User.FindFirstValue(claimType);

            return Guid.TryParse(value, out var id) ? id : null;
        }
    }
    public record CreateMembershipPlanRequest(
        Guid GymId,
        Guid? BranchId,
        string Name,
        string Code,
        string? Description,
        int DurationInDays,
        decimal Price,
        decimal RegistrationFee,
        decimal TaxPercentage);

    public record UpdateMembershipPlanRequest(
        Guid? BranchId,
        string Name,
        string Code,
        string? Description,
        int DurationInDays,
        decimal Price,
        decimal RegistrationFee,
        decimal TaxPercentage);

    public record UpdateMembershipPlanStatusRequest(bool IsActive);
}
