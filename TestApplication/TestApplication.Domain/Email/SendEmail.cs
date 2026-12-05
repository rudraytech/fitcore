namespace TestApplication.Domain.Email
{
    public class SendEmail
    {
        public required string To { get; set; }
        public string? Subject { get; set; }
        public string Body { get; set; } = "";
    }
}
