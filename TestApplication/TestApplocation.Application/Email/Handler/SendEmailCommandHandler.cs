using MediatR;
using TestApplication.Application.Email.Command;
using TestApplication.Repository.Interface;

namespace TestApplication.Application.Email.Handler
{
    public class SendEmailCommandHandler : IRequestHandler<SendEmailCommand, bool>
    {
        public readonly IEmailService _emailService;

        public SendEmailCommandHandler(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task<bool> Handle(SendEmailCommand request, CancellationToken cancellationToken)
        {
            return await _emailService.SendEmailAsync(request.SendEmail, cancellationToken);
        }
    }
}
