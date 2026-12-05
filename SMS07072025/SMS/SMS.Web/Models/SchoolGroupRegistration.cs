using System.ComponentModel.DataAnnotations;

namespace SMS.Web.Models
{
    public class SchoolGroupRegistration : CommonModel
    {
        [Key]
        public int SchoolGroupID { get; set; }
        public string? SchoolGroupName { get; set; }
        public string? ShortSchoolName { get; set; }
        public string? ContactPersonName {  get; set; }
        public string? ContactPersonPhoneNumber { get; set; }
        public string? ContactPersonEmail { get; set; }
        public string? SchoolGroupPhoneNumber { get; set; }
        public string? SchoolGroupEmailID { get; set; }
        public string? RegisteredAddress { get; set; }
        public int CountryID { get; set; }
        public int StateID { get; set; }
        public int CityID { get; set; }
        public int PinCode { get; set; }

    }
}
