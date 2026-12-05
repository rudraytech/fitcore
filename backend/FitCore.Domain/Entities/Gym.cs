using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class Gym : BaseEntity
    {
        public required string Name { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Website { get; set; }
        public Guid? CountryId { get; set; }
        public Guid? StateId { get; set; }
        public Guid? CityId { get; set; }
        public string? Address { get; set; }
        public string? PostalCode { get; set; }
        public ICollection<Branch> Branches { get; set; } = new List<Branch>();
    }
}
