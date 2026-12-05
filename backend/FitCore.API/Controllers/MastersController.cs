using FitCore.Application.Masters;
using FitCore.Application.Masters.Commands;
using FitCore.Application.Masters.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FitCore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MastersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MastersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/masters/countries
        [HttpGet("countries")]
        public async Task<IActionResult> GetCountries(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetLocationMastersQuery(LocationMasterType.Country), cancellationToken);

            return Ok(result);
        }

        // GET: api/masters/countries/{id}
        [HttpGet("countries/{id:guid}")]
        public async Task<IActionResult> GetCountry(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetLocationMastersQuery(LocationMasterType.Country, Id: id), cancellationToken);

            return result.Count == 0 ? NotFound() : Ok(result[0]);
        }

        // POST: api/masters/countries
        [HttpPost("countries")]
        public async Task<IActionResult> CreateCountry(CreateLocationMasterCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command with { Type = LocationMasterType.Country }, cancellationToken);

            return CreatedAtAction(nameof(GetCountry), new { id = result.Id }, result);
        }

        // PUT: api/masters/countries/{id}
        [HttpPut("countries/{id:guid}")]
        public async Task<IActionResult> UpdateCountry(Guid id, UpdateLocationMasterCommand command,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command with { Id = id, Type = LocationMasterType.Country }, cancellationToken);

            return Ok(result);
        }

        // DELETE: api/masters/countries/{id}
        [HttpDelete("countries/{id:guid}")]
        public async Task<IActionResult> DeleteCountry(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteLocationMasterCommand(id, LocationMasterType.Country), cancellationToken);

            return NoContent();
        }

        // GET: api/masters/states?countryId={id}
        [HttpGet("states")]
        public async Task<IActionResult> GetStates([FromQuery] Guid? countryId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetLocationMastersQuery(LocationMasterType.State, countryId), cancellationToken);

            return Ok(result);
        }

        // GET: api/masters/states/{id}
        [HttpGet("states/{id:guid}")]
        public async Task<IActionResult> GetState(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetLocationMastersQuery(LocationMasterType.State, Id: id), cancellationToken);

            return result.Count == 0 ? NotFound() : Ok(result[0]);
        }

        [HttpPost("states")]
        public async Task<IActionResult> CreateState(CreateLocationMasterCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command with { Type = LocationMasterType.State }, cancellationToken));
        }

        [HttpPut("states/{id:guid}")]
        public async Task<IActionResult> UpdateState(Guid id, UpdateLocationMasterCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command with { Id = id, Type = LocationMasterType.State }, cancellationToken));
        }

        [HttpDelete("states/{id:guid}")]
        public async Task<IActionResult> DeleteState(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteLocationMasterCommand(id, LocationMasterType.State), cancellationToken);

            return NoContent();
        }

        // GET: api/masters/cities?stateId={id}
        [HttpGet("cities")]
        public async Task<IActionResult> GetCities([FromQuery] Guid? stateId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetLocationMastersQuery(LocationMasterType.City, stateId), cancellationToken);

            return Ok(result);
        }

        [HttpGet("cities/{id:guid}")]
        public async Task<IActionResult> GetCity(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetLocationMastersQuery(LocationMasterType.City, Id: id), cancellationToken);

            return result.Count == 0 ? NotFound() : Ok(result[0]);
        }

        [HttpPost("cities")]
        public async Task<IActionResult> CreateCity(CreateLocationMasterCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command with { Type = LocationMasterType.City }, cancellationToken));
        }

        [HttpPut("cities/{id:guid}")]
        public async Task<IActionResult> UpdateCity(Guid id, UpdateLocationMasterCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command with { Id = id, Type = LocationMasterType.City }, cancellationToken));
        }

        [HttpDelete("cities/{id:guid}")]
        public async Task<IActionResult> DeleteCity(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteLocationMasterCommand(id, LocationMasterType.City), cancellationToken);

            return NoContent();
        }

        // GET: api/masters/postal-codes?cityId={id}
        [HttpGet("postal-codes")]
        public async Task<IActionResult> GetPostalCodes([FromQuery] Guid? cityId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetLocationMastersQuery(LocationMasterType.PostalCode, cityId), cancellationToken);

            return Ok(result);
        }

        [HttpGet("postal-codes/{id:guid}")]
        public async Task<IActionResult> GetPostalCode(Guid id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetLocationMastersQuery(LocationMasterType.PostalCode, Id: id), cancellationToken);

            return result.Count == 0 ? NotFound() : Ok(result[0]);
        }

        [HttpPost("postal-codes")]
        public async Task<IActionResult> CreatePostalCode(CreateLocationMasterCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command with { Type = LocationMasterType.PostalCode }, cancellationToken));
        }

        [HttpPut("postal-codes/{id:guid}")]
        public async Task<IActionResult> UpdatePostalCode(Guid id, UpdateLocationMasterCommand command, CancellationToken cancellationToken)
        {
            return Ok(await _mediator.Send(command with { Id = id, Type = LocationMasterType.PostalCode }, cancellationToken));
        }

        [HttpDelete("postal-codes/{id:guid}")]
        public async Task<IActionResult> DeletePostalCode(Guid id, CancellationToken cancellationToken)
        {
            await _mediator.Send(new DeleteLocationMasterCommand(id, LocationMasterType.PostalCode), cancellationToken);

            return NoContent();
        }
    }
}
