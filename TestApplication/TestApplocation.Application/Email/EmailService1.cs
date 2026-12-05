using MailKit.Security;
using MimeKit;
using TestApplication.Domain.Email;

namespace TestApplication.Application.Email
{
    public class EmailService1
    {
        private readonly EmailSettings _settings;

        public EmailService1(EmailSettings settings)
        {
            _settings = settings;
        }
        public async Task SendEmailAsync(
        string to,
        string subject,
        string body)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(_settings.From!));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;

            email.Body = new TextPart("html")
            {
                Text = body
            };

            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            await smtp.ConnectAsync(
                _settings.Host!,
                _settings.Port,
                SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                _settings.Username!,
                _settings.Password!);

            await smtp.SendAsync(email);

            await smtp.DisconnectAsync(true);
        }
    }
}
