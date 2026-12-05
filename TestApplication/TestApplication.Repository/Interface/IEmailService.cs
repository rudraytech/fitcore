using TestApplication.Domain.Email;

namespace TestApplication.Repository.Interface
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(SendEmail sendEmail, CancellationToken cancellationToken = default);
    }
}
