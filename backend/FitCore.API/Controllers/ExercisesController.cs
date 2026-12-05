using FitCore.Application.Features.WorkoutPlans.Commands;
using FitCore.Application.Features.WorkoutPlans.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitCore.API.Controllers
{
    [ApiController]
    [Route("api/exercises")]
    [Authorize(Roles = "SuperAdmin,Admin,BranchAdmin,Trainer")]
    public class ExercisesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ExercisesController(IMediator mediator)
        {
            _mediator = mediator;
        }
        private Guid? ClaimGuid(string name)
        {
            var value = User.FindFirstValue(name);
            return Guid.TryParse(value, out var id) ? id : null;
        }

        [HttpGet]
        public async Task<IActionResult> Get(
            Guid? gymId,
            Guid? branchId,
            bool includeInactive = false,
            string? search = null)
        {
            var result = await _mediator.Send(new GetExercisesQuery(
                gymId, branchId, includeInactive, search,
                ClaimGuid("gymId"), ClaimGuid("branchId")));

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateExerciseRequest request)
        {
            var id = await _mediator.Send(new CreateExerciseCommand(
                request.GymId,
                request.BranchId,
                request.Name,
                request.Code,
                request.Category,
                request.MuscleGroup,
                request.Equipment,
                request.Instructions,
                request.VideoUrl,
                ClaimGuid("gymId"),
                ClaimGuid("branchId")));

            return CreatedAtAction(nameof(Get), new { id }, new { id });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            UpdateExerciseRequest request)
        {
            var result = await _mediator.Send(new UpdateExerciseCommand(
                id,
                request.Name,
                request.Code,
                request.Category,
                request.MuscleGroup,
                request.Equipment,
                request.Instructions,
                request.VideoUrl,
                ClaimGuid("gymId"),
                ClaimGuid("branchId")));

            return result ? NoContent() : NotFound();
        }
    }

    public record CreateExerciseRequest(
        Guid? GymId,
        Guid? BranchId,
        string Name,
        string Code,
        string Category,
        string MuscleGroup,
        string? Equipment,
        string? Instructions,
        string? VideoUrl);

    public record UpdateExerciseRequest(
        string Name,
        string Code,
        string Category,
        string MuscleGroup,
        string? Equipment,
        string? Instructions,
        string? VideoUrl);
}
