using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class Branch : BaseEntity
    {
        public Guid GymId { get; set; }
        public Guid PostalCodeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Email { get; set; }
        public Guid? CountryId { get; set; }
        public Guid? StateId { get; set; }
        public Guid? CityId { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; } = true;
        public Gym Gym { get; set; } = null!;
        public PostalCode? PostalCode { get; set; } = null!;
        public ICollection<Member> Members { get; set; } = new List<Member>();

    }
}
