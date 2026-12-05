using SMS.Web.Models.Master;

namespace SMS.Web.ViewModel
{
    public class CityViewModel
    {
        public int CityID { get; set; }
        public string? CityName { get; set; }
        public string? CityShortName { get; set; }
        public int StateID { get; set; }
        public string? StateName { get; set; }
        public List<StateMasterModel>? StateList { get; set; }
        public int CountryID { get; set; }
        public string? CountryName { get; set; }
        public List<CountryMasterModel>? CountryList { get; set; }
        public bool IsActiveCity { get; set; }
        public bool IsActiveState { get; set; }
        public bool IsActiveCountry { get; set; }
    }
}
