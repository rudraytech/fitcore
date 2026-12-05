using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Web.Data;
using SMS.Web.Models.Master;

namespace SMS.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommonAPIController : ControllerBase
    {
        private readonly ILogger<CommonAPIController> _logger;
        private readonly SMSDbContext _dbContext;

        public CommonAPIController(ILogger<CommonAPIController> logger, SMSDbContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        [HttpGet("{id}")]
        public async Task<List<StateMasterModel>> GetStateList(int countryID)
        {

            var stateList = new List<StateMasterModel>();
            stateList = await _dbContext.State.Where(x => x.CountryID == countryID && x.IsActive).ToListAsync();
            return stateList;
        }
        public async Task<List<CityMasterModel>> GetCityList(int stateID)
        {
            var cityList = await _dbContext.City.Where(x => x.StateID == stateID && x.IsActive).ToListAsync();
            return cityList;
        }
    }
}
