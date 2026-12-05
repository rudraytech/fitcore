using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Web.Data;
using SMS.Web.Models.Master;

namespace SMS.Web.Controllers.Master
{
    public class CountryController : Controller
    {
        private readonly ILogger<CountryController> _logger;
        private readonly SMSDbContext _smsDbContext;

        public CountryController(ILogger<CountryController> logger, SMSDbContext smsDbContext)
        {
            _logger = logger;
            _smsDbContext = smsDbContext;
        }

        public async Task<IActionResult> Index()
        {
            var countries = await _smsDbContext.Country.Where(x=>x.IsActive).ToListAsync();
            return View(countries);
        }
        public IActionResult AddCountry()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddCountry(CountryMasterModel country)
        {
            if (ModelState.IsValid)
            {
                await _smsDbContext.Country.AddAsync(country);
                await _smsDbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            else
            {
                return View(country);
            }
        }
        public async Task<IActionResult> UpdateCountry(int id)
        {
            var country = new CountryMasterModel();
            country = await _smsDbContext.Country.FirstOrDefaultAsync(x => x.CountryID == id);

            return View(country);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateCountry(CountryMasterModel country)
        {
            var countryData = await _smsDbContext.Country.FirstOrDefaultAsync(x=>x.CountryID==country.CountryID);
            if (countryData != null)
            {
                countryData.CountryName = country.CountryName;
                countryData.CountryCode = country.CountryCode;
                countryData.UpdatedBy = 1;
                countryData.UpdatedDate = DateTime.Now;
                await _smsDbContext.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> DeleteCountry(int id)
        {
            var country = new CountryMasterModel();
            country = await _smsDbContext.Country.FirstOrDefaultAsync(x => x.CountryID == id);

            return View(country);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteCountry(CountryMasterModel country)
        {
            var countryData = await _smsDbContext.Country.FirstOrDefaultAsync(x => x.CountryID == country.CountryID);
            if (countryData != null)
            {
                countryData.IsActive = false;
                countryData.UpdatedBy = 1;
                countryData.UpdatedDate = DateTime.Now;
                await _smsDbContext.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
