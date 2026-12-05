namespace FitCore.Application.Features.Authentication.Dtos
{
    public class AuthResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime AccessTokenExpiresAtUtc { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Guid? GymId { get; set; }
        public Guid? BranchId { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
    }
}
