using FitCore.Domain.Entities;

namespace FitCore.Application.Features.Branches.DTOs
{
    public class BranchDto
    {
        public Guid Id { get; set; }
        public Guid GymId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public Guid? CountryId { get; set; }
        public Guid? StateId { get; set; }
        public Guid? CityId { get; set; }
        public string? Address { get; set; }
        public PostalCode? PostalCode { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}
