using FitCore.Domain.Common;

namespace FitCore.Domain.Entities
{
    public class City : BaseEntity
    {
        public Guid StateId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public State State { get; set; } = null!;
        public ICollection<PostalCode> PostalCodes { get; set; } = new List<PostalCode>();
    }
}