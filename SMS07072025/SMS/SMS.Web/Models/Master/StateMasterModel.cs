using System.ComponentModel.DataAnnotations;

namespace SMS.Web.Models.Master
{
    public class StateMasterModel : CommonModel
    {
        [Key]
        public int StateID { get; set; }
        public string? StateName { get; set; }
        public string? StateShotName { get; set; }
        public int CountryID { get; set; }
    }
}
