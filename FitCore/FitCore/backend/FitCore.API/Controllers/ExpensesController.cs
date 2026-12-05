using FitCore.Application.Features.Expenses.Commands;
using FitCore.Application.Features.Expenses.Queries;
using FitCore.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitCore.API.Controllers
{
    [ApiController]
    [Route("api/expenses")]
    [Authorize]
    public class ExpensesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ExpensesController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateExpenseCommand command, CancellationToken cancellationToken)
        {
            if (!TryGetScope(command.GymId, command.BranchId, out var gymId, out var branchId))
            {
                return Forbid();
            }

            var id = await _mediator.Send(command with
                {
                    GymId = gymId,
                    BranchId = branchId
                }, cancellationToken);

            return CreatedAtAction(nameof(GetById),
                new { id, gymId, branchId },
                new { id, message = "Expense created successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid? gymId, [FromQuery] Guid? branchId, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, [FromQuery] ExpenseCategory? category, [FromQuery] ExpenseStatus? status, [FromQuery] string? search, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
        {
            if (!TryGetScope(gymId, branchId, out var resolvedGymId, out var resolvedBranchId))
                return Forbid();

            var result = await _mediator.Send(
                new GetExpensesQuery(
                    resolvedGymId,
                    resolvedBranchId,
                    fromDate,
                    toDate,
                    category,
                    status,
                    search,
                    pageNumber,
                    pageSize),
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, [FromQuery] Guid? gymId, [FromQuery] Guid? branchId, CancellationToken cancellationToken)
        {
            if (!TryGetScope(gymId, branchId, out var resolvedGymId, out var resolvedBranchId))
                return Forbid();

            var result = await _mediator.Send(new GetExpenseByIdQuery(id, resolvedGymId, resolvedBranchId), cancellationToken);

            return Ok(result);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary([FromQuery] Guid? gymId, [FromQuery] Guid? branchId, CancellationToken cancellationToken)
        {
            if (!TryGetScope(gymId, branchId, out var resolvedGymId, out var resolvedBranchId))
                return Forbid();

            var result = await _mediator.Send(new GetExpenseSummaryQuery(resolvedGymId, resolvedBranchId), cancellationToken);

            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateExpenseCommand command, CancellationToken cancellationToken)
        {
            if (!TryGetScope(command.GymId, command.BranchId, out var gymId, out var branchId))
            {
                return Forbid();
            }

            var result = await _mediator.Send(command with
                {
                    Id = id,
                    GymId = gymId,
                    BranchId = branchId
                }, cancellationToken);

            return Ok(new { success = result, message = "Expense updated successfully." });
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, [FromQuery] Guid? gymId, [FromQuery] Guid? branchId, CancellationToken cancellationToken)
        {
            if (!TryGetScope(gymId, branchId, out var resolvedGymId, out var resolvedBranchId))
                return Forbid();

            await _mediator.Send(new DeleteExpenseCommand(id, resolvedGymId, resolvedBranchId), cancellationToken);

            return Ok(new { message = "Expense deleted successfully." });
        }

        private bool TryGetScope(Guid? requestedGymId, Guid? requestedBranchId, out Guid resolvedGymId, out Guid resolvedBranchId)
        {
            resolvedGymId = Guid.Empty;
            resolvedBranchId = Guid.Empty;

            if (User.IsInRole("SuperAdmin"))
            {
                if (!requestedGymId.HasValue || !requestedBranchId.HasValue || requestedGymId == Guid.Empty || requestedBranchId == Guid.Empty)
                {
                    return false;
                }

                resolvedGymId = requestedGymId.Value;
                resolvedBranchId = requestedBranchId.Value;
                return true;
            }

            return Guid.TryParse(User.FindFirst("gymId")?.Value, out resolvedGymId) && Guid.TryParse(User.FindFirst("branchId")?.Value, out resolvedBranchId);
        }
    }
}
