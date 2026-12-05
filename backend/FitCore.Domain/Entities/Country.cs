using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class Country : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Iso2Code { get; set; } = string.Empty;
        public string? Iso3Code { get; set; }
        public string? PhoneCode { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<State> States { get; set; } = new List<State>();
    }
}
