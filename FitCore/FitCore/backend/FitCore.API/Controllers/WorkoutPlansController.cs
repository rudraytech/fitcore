using FitCore.Application.Features.WorkoutPlans.Commands;
using FitCore.Application.Features.WorkoutPlans.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitCore.API.Controllers
{
    [ApiController]
    [Route("api/workout-plans")]
    [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,Trainer")]
    public class WorkoutPlansController : ControllerBase
    {
        private readonly IMediator _mediator;

        public WorkoutPlansController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private Guid? ClaimGuid(string claim)
        {
            var value = User.FindFirstValue(claim);
            return Guid.TryParse(value, out var id) ? id : null;
        }

        private Guid? GymId => ClaimGuid("gymId");
        private Guid? BranchId => ClaimGuid("branchId");

        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] Guid? gymId,
            [FromQuery] Guid? branchId,
            [FromQuery] bool includeInactive = false)
        {
            var result = await _mediator.Send(new GetWorkoutPlansQuery(
                gymId, branchId, includeInactive, GymId, BranchId));

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(
                new GetWorkoutPlanByIdQuery(id, GymId, BranchId));

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateWorkoutPlanRequest request)
        {
            var id = await _mediator.Send(new CreateWorkoutPlanCommand(
                request.GymId,
                request.BranchId,
                request.Name,
                request.Code,
                request.Description,
                request.DurationInWeeks,
                request.Level,
                request.Goal,
                request.Days,
                GymId,
                BranchId));

            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            UpdateWorkoutPlanRequest request)
        {
            var result = await _mediator.Send(new UpdateWorkoutPlanCommand(
                id,
                request.BranchId,
                request.Name,
                request.Code,
                request.Description,
                request.DurationInWeeks,
                request.Level,
                request.Goal,
                request.Days,
                GymId,
                BranchId));

            return result ? NoContent() : NotFound();
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<IActionResult> ChangeStatus(
            Guid id,
            ChangeStatusRequest request)
        {
            var result = await _mediator.Send(
                new ChangeWorkoutPlanStatusCommand(
                    id, request.IsActive, GymId, BranchId));

            return result ? NoContent() : NotFound();
        }
    }

    public record CreateWorkoutPlanRequest(
        Guid? GymId,
        Guid? BranchId,
        string Name,
        string Code,
        string? Description,
        int DurationInWeeks,
        string Level,
        string Goal,
        List<WorkoutPlanDayInput> Days);

    public record UpdateWorkoutPlanRequest(
        Guid? BranchId,
        string Name,
        string Code,
        string? Description,
        int DurationInWeeks,
        string Level,
        string Goal,
        List<WorkoutPlanDayInput> Days);

    public record ChangeStatusRequest(bool IsActive);
}
