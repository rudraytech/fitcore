using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestApplication.Application.Email;
using TestApplication.Application.Email.Command;
using TestApplication.Domain.Email;

namespace TestApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        public readonly IMediator _mediator;

        public EmailController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> SendEmail([FromBody] SendEmail sendEmail)
        {
            var result = await _mediator.Send(new SendEmailCommand(sendEmail));

            return Ok(new
            {
                message = "Email sent successfully"
            });
        }
    }
}
