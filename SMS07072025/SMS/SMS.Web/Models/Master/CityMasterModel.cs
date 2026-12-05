using System.ComponentModel.DataAnnotations;

namespace SMS.Web.Models.Master
{
    public class CityMasterModel : CommonModel
    {
        [Key]
        public int CityID { get; set; }
        public string? CityName { get; set; }
        public string? CityShortName {  get; set; }
        public int StateID { get; set; }
    }
}
