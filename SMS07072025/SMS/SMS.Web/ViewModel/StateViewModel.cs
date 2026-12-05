using SMS.Web.Models;
using SMS.Web.Models.Master;
using System.ComponentModel.DataAnnotations;

namespace SMS.Web.ViewModel
{
    public class StateViewModel : CommonModel
    {
        public int StateID { get; set; }
        public string? StateName { get; set; }
        public string? StateShotName { get; set; }
        [Display(Name ="Country")]
        public List<CountryMasterModel>? Countries { get; set; }
        public int CountryID { get; set; }
        public string? Country{ get; set; }
    }
}
