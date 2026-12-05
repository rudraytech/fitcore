using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class PostalCode : BaseEntity
    {
        public Guid CityId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string? AreaName { get; set; }
        public bool IsActive { get; set; } = true;
        public City City { get; set; } = null!;
    }
}