using SMS.Web.Models.Master;

namespace SMS.Web.ViewModel
{
    public class SchoolGroupRegistrationViewModel
    {
        public int SchoolGroupID { get; set; }
        public string? SchoolGroupName { get; set; }
        public string? ShortSchoolName { get; set; }
        public string? ContactPersonName { get; set; }
        public string? ContactPersonPhoneNumber { get; set; }
        public string? ContactPersonEmail { get; set; }
        public string? SchoolGroupPhoneNumber { get; set; }
        public string? SchoolGroupEmailID { get; set; }
        public string? RegisteredAddress { get; set; }
        public int CountryID { get; set; }
        public string? CountryName { get; set; }
        public List<CountryMasterModel>? Countries { get; set; }
        public int StateID { get; set; }
        public string? StateName { get; set; }
        public List<StateMasterModel>? States { get; set; }
        public int CityID { get; set; }
        public string? CityName { get; set; }
        public List<CityMasterModel>? Cities { get; set; }
        public int PinCode { get; set; }
    }
}
