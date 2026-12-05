namespace FitCore.Application.Features.Users.DTOs
{
    public class CreateUserRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        // Used only by SuperAdmin.
        public Guid? GymId { get; set; }
        public Guid? BranchId { get; set; }

    }
}
