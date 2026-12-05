using FitCore.Application.Features.WorkoutPlans.Commands;
using FitCore.Application.Features.WorkoutPlans.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitCore.API.Controllers
{
    [ApiController]
    [Route("api/member-workouts")]
    [Authorize]
    public class MemberWorkoutsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MemberWorkoutsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private Guid? ClaimGuid(string name)
        {
            var value = User.FindFirstValue(name);
            return Guid.TryParse(value, out var id) ? id : null;
        }

        private Guid? UserId => ClaimGuid(ClaimTypes.NameIdentifier)
                                ?? ClaimGuid("sub");

        [HttpGet("assignments")]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,Trainer")]
        public async Task<IActionResult> GetAssignments(Guid? memberId)
        {
            var result = await _mediator.Send(new GetMemberWorkoutPlansQuery(
                memberId, ClaimGuid("gymId"), ClaimGuid("branchId")));

            return Ok(result);
        }

        [HttpPost("assign")]
        [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,Trainer")]
        public async Task<IActionResult> Assign(AssignWorkoutRequest request)
        {
            var id = await _mediator.Send(new AssignWorkoutPlanCommand(
                request.GymId,
                request.BranchId,
                request.MemberId,
                request.WorkoutPlanId,
                request.StartDate,
                request.TrainerId,
                request.Notes,
                ClaimGuid("gymId"),
                ClaimGuid("branchId")));

            return Ok(new { id });
        }

        [HttpGet("assignments/{assignmentId:guid}/sessions")]
        public async Task<IActionResult> GetSessions(
            Guid assignmentId,
            DateOnly? fromDate,
            DateOnly? toDate)
        {
            var result = await _mediator.Send(new GetMemberWorkoutSessionsQuery(
                assignmentId,
                fromDate,
                toDate,
                ClaimGuid("gymId"),
                ClaimGuid("branchId"),
                IsInRole("Member") ? UserId : null));

            return Ok(result);
        }

        [HttpPost("sessions/{sessionId:guid}/start")]
        [Authorize(Roles = "Member,Trainer,Admin,BranchAdmin,SuperAdmin")]
        public async Task<IActionResult> Start(Guid sessionId)
        {
            await _mediator.Send(new StartWorkoutSessionCommand(
                sessionId,
                ClaimGuid("gymId"),
                ClaimGuid("branchId"),
                IsInRole("Member") ? UserId : null));

            return NoContent();
        }

        [HttpPut("sessions/{sessionId:guid}")]
        [Authorize(Roles = "Member,Trainer,Admin,BranchAdmin,SuperAdmin")]
        public async Task<IActionResult> Save(
            Guid sessionId,
            SaveWorkoutSessionRequest request)
        {
            await _mediator.Send(new SaveWorkoutSessionCommand(
                sessionId,
                request.Notes,
                request.DurationMinutes,
                request.Exercises,
                ClaimGuid("gymId"),
                ClaimGuid("branchId"),
                IsInRole("Member") ? UserId : null));

            return NoContent();
        }

        [HttpPost("sessions/{sessionId:guid}/finish")]
        [Authorize(Roles = "Member,Trainer,Admin,BranchAdmin,SuperAdmin")]
        public async Task<IActionResult> Finish(
            Guid sessionId,
            FinishWorkoutSessionRequest request)
        {
            await _mediator.Send(new FinishWorkoutSessionCommand(
                sessionId,
                request.Skipped,
                request.Notes,
                ClaimGuid("gymId"),
                ClaimGuid("branchId"),
                IsInRole("Member") ? UserId : null));

            return NoContent();
        }

        private bool IsInRole(string role) => User.IsInRole(role);
    }

    public record AssignWorkoutRequest(
        Guid? GymId,
        Guid? BranchId,
        Guid MemberId,
        Guid WorkoutPlanId,
        DateOnly StartDate,
        Guid TrainerId,
        string? Notes);

    public record SaveWorkoutSessionRequest(
        string? Notes,
        int? DurationMinutes,
        List<ExerciseLogInput> Exercises);

    public record FinishWorkoutSessionRequest(
        bool Skipped,
        string? Notes);
}
