namespace FitCore.Application.Features.Authentication.Dtos
{
    public class CurrentUserDto
    {
        public Guid UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Guid? GymId { get; set; }
        public Guid? BranchId { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
    }
}
