using FitCore.Application.Features.Enquiries.Commands;
using FitCore.Application.Features.Enquiries.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitCore.API.Controllers
{
    [ApiController]
    [Route("api/enquiries")]
    [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,Receptionist")]
    public class EnquiriesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EnquiriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private bool IsSuperAdmin => User.IsInRole("SuperAdmin");

        private Guid? CurrentGymId => Guid.TryParse(User.FindFirst("gymId")?.Value, out var id) ? id : null;

        private Guid? CurrentBranchId => Guid.TryParse(User.FindFirst("branchId")?.Value, out var id) ? id : null;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool includeInactive = false, [FromQuery] Guid? gymId = null, [FromQuery] Guid? branchId = null, CancellationToken cancellationToken = default)
        {
            if (!IsSuperAdmin && !CurrentGymId.HasValue)
                return Forbid();

            var effectiveGymId = IsSuperAdmin ? gymId : CurrentGymId;
            var effectiveBranchId = CurrentBranchId ?? branchId;

            if (!IsSuperAdmin && CurrentBranchId.HasValue && branchId.HasValue && branchId != CurrentBranchId)
            {
                return Forbid();
            }

            var result = await _mediator.Send(new GetEnquiriesQuery(effectiveGymId, effectiveBranchId, includeInactive), cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var enquiry = await _mediator.Send(new GetEnquiryByIdQuery(id), cancellationToken);

            if (enquiry == null)
                return NotFound();

            if (!CanAccess(enquiry.GymId, enquiry.BranchId))
                return Forbid();

            return Ok(enquiry);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEnquiryRequest request, CancellationToken cancellationToken)
        {
            if (!IsSuperAdmin && !CurrentGymId.HasValue)
                return Forbid();

            var gymId = IsSuperAdmin ? request.GymId : CurrentGymId!.Value;

            if (!IsSuperAdmin && CurrentBranchId.HasValue && request.BranchId != CurrentBranchId.Value)
            {
                return Forbid();
            }

            var id = await _mediator.Send(new CreateEnquiryCommand(gymId, request.BranchId, request.Name, request.MobileNumber, request.Email, request.MembershipPlan, request.EnquirySource, request.FollowUpDate, request.Remarks), cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEnquiryRequest request, CancellationToken cancellationToken)
        {
            var existing = await _mediator.Send(new GetEnquiryByIdQuery(id), cancellationToken);

            if (existing == null)
                return NotFound();

            if (!CanAccess(existing.GymId, existing.BranchId))
                return Forbid();

            if (CurrentBranchId.HasValue && request.BranchId != CurrentBranchId.Value)
            {
                return Forbid();
            }

            var result = await _mediator.Send(
                new UpdateEnquiryCommand(
                    id,
                    request.BranchId,
                    request.Name,
                    request.MobileNumber,
                    request.Email,
                    request.MembershipPlan,
                    request.EnquirySource,
                    request.FollowUpDate,
                    request.Status,
                    request.Remarks),
                cancellationToken);

            return result ? NoContent() : NotFound();
        }

        [HttpPost("{id:guid}/convert")]
        public async Task<IActionResult> Convert(Guid id, CancellationToken cancellationToken)
        {
            var existing = await _mediator.Send(new GetEnquiryByIdQuery(id), cancellationToken);

            if (existing == null)
                return NotFound();

            if (!CanAccess(existing.GymId, existing.BranchId))
                return Forbid();

            var memberId = await _mediator.Send(new ConvertEnquiryCommand(id), cancellationToken);

            return Ok(new
            {
                message = "Enquiry converted successfully.",
                memberId
            });
        }

        private bool CanAccess(Guid gymId, Guid branchId)
        {
            if (IsSuperAdmin)
                return true;

            if (!CurrentGymId.HasValue || CurrentGymId.Value != gymId)
                return false;

            if (CurrentBranchId.HasValue &&
                CurrentBranchId.Value != branchId)
                return false;

            return true;
        }
    }
    public class CreateEnquiryRequest
    {
        public Guid GymId { get; set; }
        public Guid BranchId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? MembershipPlan { get; set; }
        public string EnquirySource { get; set; } = "Walk-in";
        public DateTime? FollowUpDate { get; set; }
        public string? Remarks { get; set; }
    }

    public class UpdateEnquiryRequest
    {
        public Guid BranchId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? MembershipPlan { get; set; }
        public string EnquirySource { get; set; } = "Walk-in";
        public DateTime? FollowUpDate { get; set; }
        public FitCore.Domain.Enums.EnquiryStatus Status { get; set; }
        public string? Remarks { get; set; }
    }
}
