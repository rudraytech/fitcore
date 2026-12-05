using MediatR;
using TestApplication.Domain.Email;

namespace TestApplication.Application.Email.Command
{
    public class SendEmailCommand : IRequest<bool>
    {
        public SendEmail SendEmail { get; }

        public SendEmailCommand(SendEmail sendEmail)
        {
            SendEmail = sendEmail;
        }
    }
}
