using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SMS.Web.Models.Master
{
    public class CountryMasterModel : CommonModel
    {
        [Key]
        public int CountryID { get; set; }
        [Required(ErrorMessage = "Country Name is required!")]
        [DisplayName("Country Name")]
        public string? CountryName { get; set; }
        [Required(ErrorMessage = "Country Short Name is required!")]
        [DisplayName("Country Short Name")]
        public string? CountryCode { get; set; }
    }
}
