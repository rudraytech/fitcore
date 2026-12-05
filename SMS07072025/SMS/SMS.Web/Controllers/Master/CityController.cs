using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Web.Data;
using SMS.Web.Models.Master;
using SMS.Web.ViewModel;

namespace SMS.Web.Controllers.Master
{
    public class CityController : Controller
    {
        private readonly ILogger<CityController> _logger;
        private readonly SMSDbContext _smsDbContext;

        public CityController(ILogger<CityController> logger, SMSDbContext smsDbContext)
        {
            _logger = logger;
            _smsDbContext = smsDbContext;
        }

        public async Task<IActionResult> Index()
        {
            var cityList = new List<CityViewModel>();
            cityList= await _smsDbContext.City.Where(x=>x.IsActive).Join(_smsDbContext.State.Where(x=>x.IsActive),
                c=>c.StateID,
                s=>s.StateID,
                (c, s)=> new {
                    c.CityID,
                    c.CityName,
                    s.StateID,
                    s.StateName,
                    s.CountryID,
                }).Join(_smsDbContext.Country,
                    s=>s.CountryID,
                    c=>c.CountryID,
                    (s, c)=> new CityViewModel
                    {
                        CityID=s.CityID,
                        CityName=s.CityName,
                        StateID=s.StateID,
                        StateName=s.StateName,
                        CountryID=s.CountryID,
                        CountryName=c.CountryName,
                        IsActiveCountry=c.IsActive,
                    }).Where(x=>x.IsActiveCountry).ToListAsync();
            return View(cityList);
        }
        public async Task<IActionResult> AddCity()
        {
            var studentModel = new CityViewModel();
            studentModel.CountryList = await _smsDbContext.Country.Where(x=>x.IsActive).ToListAsync();
            return View(studentModel);
        }
        [HttpPost]
        public async Task<IActionResult> AddCity(CityMasterModel city)
        {
            await _smsDbContext.City.AddAsync(city);
            await _smsDbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> EditCity(int id)
        {
            var city = new CityViewModel();
            city = await _smsDbContext.City.Join(_smsDbContext.State,
                c => c.StateID,
                s => s.StateID,
                (c, s) => new {
                    c.CityID,
                    c.CityName,
                    c.CityShortName,
                    s.StateID,
                    s.StateName,
                    s.CountryID
                }).Join(_smsDbContext.Country,
                    s => s.CountryID,
                    c => c.CountryID,
                    (s, c) => new CityViewModel
                    {
                        CityID = s.CityID,
                        CityName = s.CityName,
                        CityShortName = s.CityShortName,
                        StateID = s.StateID,
                        StateName = s.StateName,
                        CountryID = s.CountryID,
                        CountryName = c.CountryName
                    }).Where(x => x.CityID == id).FirstOrDefaultAsync();
            city.CountryList = await _smsDbContext.Country.Where(x=>x.IsActive).ToListAsync();
            city.StateList = await _smsDbContext.State.Where(x => x.CountryID == city.CountryID && x.IsActive).ToListAsync();
            return View(city);
        }
        [HttpPost]
        public async Task<IActionResult> EditCity(CityViewModel city)
        {
            var cityData = await _smsDbContext.City.Where(x => x.CityID == city.CityID).FirstOrDefaultAsync();
            if (cityData != null)
            {
                cityData.CityName = city.CityName;
                cityData.CityShortName = city.CityShortName;
                cityData.StateID = city.StateID;
                cityData.UpdatedBy = 1;
                cityData.UpdatedDate = DateTime.Now;
                await _smsDbContext.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> DeleteCity(int id)
        {
            var city = new CityViewModel();
            city = await _smsDbContext.City.Join(_smsDbContext.State,
                c => c.StateID,
                s => s.StateID,
                (c, s) => new {
                    c.CityID,
                    c.CityName,
                    c.CityShortName,
                    s.StateID,
                    s.StateName,
                    s.CountryID
                }).Join(_smsDbContext.Country,
                    s => s.CountryID,
                    c => c.CountryID,
                    (s, c) => new CityViewModel
                    {
                        CityID = s.CityID,
                        CityName = s.CityName,
                        CityShortName = s.CityShortName,
                        StateID = s.StateID,
                        StateName = s.StateName,
                        CountryID = s.CountryID,
                        CountryName = c.CountryName
                    }).Where(x => x.CityID == id).FirstOrDefaultAsync();
            city.CountryList = await _smsDbContext.Country.Where(x => x.IsActive).ToListAsync();
            city.StateList = await _smsDbContext.State.Where(x => x.CountryID == city.CountryID && x.IsActive).ToListAsync();
            return View(city);
        }

        public async Task<JsonResult> GetStateList(int countryID)
        {
            var stateList = await _smsDbContext.State.Where(x => x.CountryID == countryID && x.IsActive).ToListAsync();
            return Json(stateList);
        }
        public async Task<JsonResult> GetCityList(int stateID)
        {
            var cityList = await _smsDbContext.City.Where(x => x.StateID == stateID && x.IsActive).ToListAsync();
            return Json(cityList);
        }
    }
}
