using Microsoft.EntityFrameworkCore;
using SMS.Web.Models;
using SMS.Web.Models.Master;

namespace SMS.Web.Data
{
    public class SMSDbContext:DbContext
    {
        public SMSDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<CountryMasterModel> Country { get; set; }
        public DbSet<StateMasterModel> State { get; set; }
        public DbSet<CityMasterModel> City { get; set; }
        public DbSet<SchoolGroupRegistration> SchoolGroupRegistrations { get; set; }
    }
}
