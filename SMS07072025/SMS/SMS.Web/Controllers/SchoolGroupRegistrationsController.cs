using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32.SafeHandles;
using SMS.Web.Data;
using SMS.Web.Models;
using SMS.Web.ViewModel;

namespace SMS.Web.Controllers
{
    public class SchoolGroupRegistrationsController : Controller
    {
        private readonly ILogger<SchoolGroupRegistrationsController> _logger;
        private readonly SMSDbContext _dbContext;

        public SchoolGroupRegistrationsController(ILogger<SchoolGroupRegistrationsController> logger, SMSDbContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var registeredSchool = await _dbContext.SchoolGroupRegistrations.Where(x=>x.IsActive).Join(_dbContext.City.Where(x => x.IsActive), sgr => sgr.CityID, city => city.CityID, (sgr, city) => new
            {
                sgr.SchoolGroupID,
                sgr.SchoolGroupName,
                sgr.ShortSchoolName,
                sgr.ContactPersonName,
                sgr.ContactPersonPhoneNumber,
                sgr.ContactPersonEmail,
                sgr.SchoolGroupPhoneNumber,
                sgr.SchoolGroupEmailID,
                sgr.RegisteredAddress,
                city.CityName,
                city.StateID,
                sgr.PinCode,
            }).Join(_dbContext.State.Where(x => x.IsActive), city => city.StateID, state => state.StateID, (city, state) => new
            {
                city.SchoolGroupID,
                city.SchoolGroupName,
                city.ShortSchoolName,
                city.ContactPersonName,
                city.ContactPersonPhoneNumber,
                city.ContactPersonEmail,
                city.SchoolGroupPhoneNumber,
                city.SchoolGroupEmailID,
                city.RegisteredAddress,
                city.CityName,
                state.StateName,
                state.CountryID,
                city.PinCode,
            }).Join(_dbContext.Country.Where(x => x.IsActive), state => state.CountryID, country => country.CountryID, (state, country) => new SchoolGroupRegistrationViewModel
            {
                SchoolGroupID = state.SchoolGroupID,
                SchoolGroupName = state.SchoolGroupName,
                ContactPersonPhoneNumber = state.ContactPersonPhoneNumber,
                ContactPersonName = state.ContactPersonName,
                ContactPersonEmail = state.ContactPersonEmail,
                SchoolGroupPhoneNumber = state.SchoolGroupPhoneNumber,
                SchoolGroupEmailID = state.SchoolGroupEmailID,
                RegisteredAddress = state.RegisteredAddress,
                CountryName = country.CountryName,
                StateName = state.StateName,
                CityName = state.CityName,
                PinCode = state.PinCode,
            }).ToListAsync();
            return View(registeredSchool);
        }
        public async Task<IActionResult> AddSchoolGroup()
        {
            SchoolGroupRegistrationViewModel model = new SchoolGroupRegistrationViewModel();
            model.Countries= await _dbContext.Country.Where(x=>x.IsActive).ToListAsync();
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> AddSchoolGroup(SchoolGroupRegistrationViewModel schoolGroup)
        {
            SchoolGroupRegistration school = new SchoolGroupRegistration();
            school.SchoolGroupName = schoolGroup.SchoolGroupName;
            school.ShortSchoolName = schoolGroup.ShortSchoolName;
            school.ContactPersonName = schoolGroup.ContactPersonName;
            school.ContactPersonPhoneNumber = schoolGroup.ContactPersonPhoneNumber;
            school.ContactPersonEmail = schoolGroup.ContactPersonEmail;
            school.SchoolGroupPhoneNumber = schoolGroup.SchoolGroupPhoneNumber;
            school.SchoolGroupEmailID = schoolGroup.SchoolGroupEmailID;
            school.RegisteredAddress = schoolGroup.RegisteredAddress;
            school.CountryID = schoolGroup.CountryID;
            school.StateID = schoolGroup.StateID;
            school.CityID = schoolGroup.CityID;
            school.PinCode = schoolGroup.PinCode;
            await _dbContext.AddAsync(school);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public IActionResult EditSchoolGroup(int id)
        {
            var registeredSchool = _dbContext.SchoolGroupRegistrations.Where(x => x.IsActive).Join(_dbContext.City.Where(x => x.IsActive), sgr => sgr.CityID, city => city.CityID, (sgr, city) => new
            {
                sgr.SchoolGroupID,
                sgr.SchoolGroupName,
                sgr.ContactPersonName,
                sgr.ContactPersonPhoneNumber,
                sgr.ContactPersonEmail,
                sgr.SchoolGroupPhoneNumber,
                sgr.SchoolGroupEmailID,
                sgr.RegisteredAddress,
                sgr.CityID,
                city.CityName,
                city.StateID,
                sgr.PinCode,
            }).Join(_dbContext.State.Where(x => x.IsActive), city => city.StateID, state => state.StateID, (city, state) => new
            {
                city.SchoolGroupID,
                city.SchoolGroupName,
                city.ContactPersonName,
                city.ContactPersonPhoneNumber,
                city.ContactPersonEmail,
                city.SchoolGroupPhoneNumber,
                city.SchoolGroupEmailID,
                city.RegisteredAddress,
                city.CityID,
                city.CityName,
                state.StateID,
                state.StateName,
                state.CountryID,
                city.PinCode,
            }).Join(_dbContext.Country.Where(x => x.IsActive), state => state.CountryID, country => country.CountryID, (state, country) => new SchoolGroupRegistrationViewModel
            {
                SchoolGroupID = state.SchoolGroupID,
                SchoolGroupName = state.SchoolGroupName,
                ContactPersonName = state.ContactPersonName,
                ContactPersonPhoneNumber = state.ContactPersonPhoneNumber,
                ContactPersonEmail = state.ContactPersonEmail,
                SchoolGroupPhoneNumber = state.SchoolGroupPhoneNumber,
                SchoolGroupEmailID = state.SchoolGroupEmailID,
                RegisteredAddress = state.RegisteredAddress,
                CountryID = country.CountryID,
                CountryName = country.CountryName,
                Countries = _dbContext.Country.Where(x => x.IsActive).ToList(),
                StateID = state.StateID,
                StateName = state.StateName,
                States = _dbContext.State.Where(x => x.CountryID==country.CountryID && x.IsActive).ToList(),
                CityID = state.CityID,
                CityName = state.CityName,
                Cities = _dbContext.City.Where(x => x.StateID == state.StateID && x.IsActive).ToList(),
                PinCode = state.PinCode,
            }).Where(x=>x.SchoolGroupID==id).FirstOrDefault();
            return View(registeredSchool);
        }
        [HttpPost]
        public IActionResult EditSchoolGroup(SchoolGroupRegistrationViewModel schoolGroup)
        {
            var school = _dbContext.SchoolGroupRegistrations.Where(x => x.SchoolGroupID == schoolGroup.SchoolGroupID).FirstOrDefault();
            if (school != null)
            {
                school.SchoolGroupName = schoolGroup.SchoolGroupName;
                school.ContactPersonName = schoolGroup.ContactPersonName;
                school.ContactPersonPhoneNumber = schoolGroup.ContactPersonPhoneNumber;
                school.ContactPersonEmail = schoolGroup.ContactPersonEmail;
                school.SchoolGroupPhoneNumber = schoolGroup.SchoolGroupPhoneNumber;
                school.SchoolGroupEmailID = schoolGroup.SchoolGroupEmailID;
                school.RegisteredAddress = schoolGroup.RegisteredAddress;
                school.CountryID = schoolGroup.CountryID;
                school.StateID = schoolGroup.StateID;
                school.CityID = schoolGroup.CityID;
                school.PinCode = schoolGroup.PinCode;
                school.UpdatedBy = 1;
                school.UpdatedDate = DateTime.Now;
                _dbContext.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        public IActionResult DeleteSchoolGroup(int id)
        {
            var registeredSchool = _dbContext.SchoolGroupRegistrations.Where(x => x.IsActive).Join(_dbContext.City.Where(x => x.IsActive), sgr => sgr.CityID, city => city.CityID, (sgr, city) => new
            {
                sgr.SchoolGroupID,
                sgr.SchoolGroupName,
                sgr.ContactPersonName,
                sgr.ContactPersonPhoneNumber,
                sgr.ContactPersonEmail,
                sgr.SchoolGroupPhoneNumber,
                sgr.SchoolGroupEmailID,
                sgr.RegisteredAddress,
                sgr.CityID,
                city.CityName,
                city.StateID,
                sgr.PinCode,
            }).Join(_dbContext.State.Where(x => x.IsActive), city => city.StateID, state => state.StateID, (city, state) => new
            {
                city.SchoolGroupID,
                city.SchoolGroupName,
                city.ContactPersonName,
                city.ContactPersonPhoneNumber,
                city.ContactPersonEmail,
                city.SchoolGroupPhoneNumber,
                city.SchoolGroupEmailID,
                city.RegisteredAddress,
                city.CityID,
                city.CityName,
                state.StateID,
                state.StateName,
                state.CountryID,
                city.PinCode,
            }).Join(_dbContext.Country.Where(x => x.IsActive), state => state.CountryID, country => country.CountryID, (state, country) => new SchoolGroupRegistrationViewModel
            {
                SchoolGroupID = state.SchoolGroupID,
                SchoolGroupName = state.SchoolGroupName,
                ContactPersonName = state.ContactPersonName,
                ContactPersonPhoneNumber = state.ContactPersonPhoneNumber,
                ContactPersonEmail = state.ContactPersonEmail,
                SchoolGroupPhoneNumber = state.SchoolGroupPhoneNumber,
                SchoolGroupEmailID = state.SchoolGroupEmailID,
                RegisteredAddress = state.RegisteredAddress,
                CountryID = country.CountryID,
                CountryName = country.CountryName,
                Countries = _dbContext.Country.Where(x => x.IsActive).ToList(),
                StateID = state.StateID,
                StateName = state.StateName,
                States = _dbContext.State.Where(x => x.CountryID == country.CountryID && x.IsActive).ToList(),
                CityID = state.CityID,
                CityName = state.CityName,
                Cities = _dbContext.City.Where(x => x.StateID == state.StateID && x.IsActive).ToList(),
                PinCode = state.PinCode,
            }).Where(x => x.SchoolGroupID == id).FirstOrDefault();
            return View(registeredSchool);
        }
        [HttpPost]
        public IActionResult DeleteSchoolGroup(SchoolGroupRegistrationViewModel schoolGroup)
        {
            var school = _dbContext.SchoolGroupRegistrations.Where(x => x.SchoolGroupID == schoolGroup.SchoolGroupID).FirstOrDefault();
            if (school != null)
            {
                school.IsActive = false;
                school.UpdatedBy = 1;
                school.UpdatedDate = DateTime.Now;
                _dbContext.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
