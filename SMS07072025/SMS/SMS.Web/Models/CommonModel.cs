namespace SMS.Web.Models
{
    public class CommonModel
    {
        public int CreatedBy { get; set; } = 1;
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public int UpdatedBy { get; set; } = 1;
        public DateTime UpdatedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
}
