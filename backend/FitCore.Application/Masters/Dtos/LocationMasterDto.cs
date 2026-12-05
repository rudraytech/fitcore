namespace FitCore.Application.Masters.Dtos
{
    public class LocationMasterDto
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public string? Iso2Code { get; set; }
        public string? Iso3Code { get; set; }
        public string? PhoneCode { get; set; }
    }
}
