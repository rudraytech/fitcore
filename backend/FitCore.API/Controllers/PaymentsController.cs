using FitCore.Application.Features.Payments.Commands;
using FitCore.Application.Features.Payments.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitCore.API.Controllers
{
    [ApiController]
    [Route("api/payments")]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PaymentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private bool IsSuperAdmin =>
        User.IsInRole("SuperAdmin");

        private Guid? GetScopeId(string claimName, Guid? requestedId)
        {
            if (IsSuperAdmin)
                return requestedId;

            var claimValue = User.FindFirst(claimName)?.Value;

            return Guid.TryParse(claimValue, out var id)
                ? id
                : null;
        }

        private bool TryGetScope(Guid? requestedGymId, Guid? requestedBranchId, out Guid gymId, out Guid branchId)
        {
            gymId = Guid.Empty;
            branchId = Guid.Empty;

            var gym = GetScopeId("gymId", requestedGymId);
            var branch = GetScopeId("branchId", requestedBranchId);

            if (!gym.HasValue || !branch.HasValue)
                return false;

            gymId = gym.Value;
            branchId = branch.Value;

            return true;
        }

        [HttpPost("manual")]
        public async Task<IActionResult> CreateManualPayment([FromBody] CreateManualPaymentCommand command, CancellationToken cancellationToken)
        {
            if (!TryGetScope(command.GymId, command.BranchId, out var gymId, out var branchId))
                return BadRequest("A valid gym and branch scope is required.");

            command.GymId = gymId;
            command.BranchId = branchId;

            var id = await _mediator.Send(command, cancellationToken);

            return CreatedAtAction( nameof(GetById), new { id }, new { id, message = "Payment recorded successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> GetPayments([FromQuery] Guid? memberId, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, [FromQuery] int? paymentMethod, [FromQuery] int? status, [FromQuery] Guid? gymId, [FromQuery] Guid? branchId, CancellationToken cancellationToken)
        {
            if (!TryGetScope(gymId, branchId, out var scopedGymId, out var scopedBranchId))
                return BadRequest("A valid gym and branch scope is required.");

            var result = await _mediator.Send(new GetPaymentsQuery
            {
                MemberId = memberId,
                FromDate = fromDate,
                ToDate = toDate,
                PaymentMethod = paymentMethod,
                Status = status,
                GymId = scopedGymId,
                BranchId = scopedBranchId
            }, cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, [FromQuery] Guid? gymId, [FromQuery] Guid? branchId, CancellationToken cancellationToken)
        {
            if (!TryGetScope(gymId, branchId, out var scopedGymId, out var scopedBranchId))
                return BadRequest("A valid gym and branch scope is required.");

            var result = await _mediator.Send(new GetPaymentByIdQuery(id, scopedGymId, scopedBranchId), cancellationToken);

            return result == null ? NotFound() : Ok(result);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, [FromQuery] Guid? gymId, [FromQuery] Guid? branchId, CancellationToken cancellationToken)
        {
            if (!TryGetScope(gymId, branchId, out var scopedGymId, out var scopedBranchId))
                return BadRequest("A valid gym and branch scope is required.");

            var result = await _mediator.Send(new GetPaymentSummaryQuery(fromDate, toDate, scopedGymId, scopedBranchId), cancellationToken);

            return Ok(result);
        }

        [HttpPost("{id:guid}/refund")]
        public async Task<IActionResult> Refund(Guid id, [FromBody] RefundRequest request, [FromQuery] Guid? gymId, [FromQuery] Guid? branchId, CancellationToken cancellationToken)
        {
            if (!TryGetScope(gymId, branchId, out var scopedGymId, out var scopedBranchId))
                return BadRequest("A valid gym and branch scope is required.");

            await _mediator.Send(new RefundPaymentCommand(
                id,
                request.RefundAmount,
                request.RefundReference,
                request.Reason,
                scopedGymId,
                scopedBranchId), cancellationToken);

            return Ok(new { message = "Refund recorded successfully." });
        }

        [HttpPost("{id:guid}/cancel")]
        public async Task<IActionResult> Cancel(Guid id, [FromQuery] Guid? gymId, [FromQuery] Guid? branchId, CancellationToken cancellationToken)
        {
            if (!TryGetScope(gymId, branchId, out var scopedGymId, out var scopedBranchId))
                return BadRequest("A valid gym and branch scope is required.");

            await _mediator.Send(new CancelPaymentCommand(id, scopedGymId, scopedBranchId), cancellationToken);

            return Ok(new { message = "Payment cancelled successfully." });
        }
    }
    public class RefundRequest
    {
        public decimal RefundAmount { get; set; }
        public string? RefundReference { get; set; }
        public string? Reason { get; set; }
    }
}
