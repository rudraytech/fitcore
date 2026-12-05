using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.Web.Data;
using SMS.Web.Models.Master;
using SMS.Web.ViewModel;

namespace SMS.Web.Controllers.Master
{
    public class StateController : Controller
    {
        private readonly ILogger<StateController> _logger;
        private readonly SMSDbContext _smsDbContext;

        public StateController(ILogger<StateController> logger, SMSDbContext smsDbContext)
        {
            _logger = logger;
            _smsDbContext = smsDbContext;
        }

        public async Task<IActionResult> Index()
        {
            var stateList = new List<StateViewModel>();
            stateList = await _smsDbContext.State.Join(_smsDbContext.Country,
                ai => ai.CountryID,
                al => al.CountryID,
                (ai, al) => new StateViewModel
                {
                    StateID=ai.StateID,
                    StateName=ai.StateName,
                    StateShotName=ai.StateShotName,
                    Country=al.CountryName,
                    CreatedBy=ai.CreatedBy,
                    CreateDate=ai.CreateDate,
                    UpdatedBy=ai.UpdatedBy,
                    UpdatedDate=ai.UpdatedDate,
                    IsActive=ai.IsActive,
                }).Where(x=>x.IsActive).ToListAsync();
            return View(stateList);
        }
        public async Task<IActionResult> AddState()
        {
            StateViewModel  state = new StateViewModel();
            state.Countries = await _smsDbContext.Country.Where(x=>x.IsActive).ToListAsync();
            return View(state);
        }
        [HttpPost]
        public async Task<IActionResult> AddState(StateViewModel state)
        {
            var stateData = new StateMasterModel();
            stateData.StateName = state.StateName;
            stateData.StateShotName = state.StateShotName;
            stateData.CountryID = state.CountryID;
            await _smsDbContext.State.AddAsync(stateData);
            await _smsDbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> UpdateState(int id)
        {
            var state = new StateViewModel();
            state = await _smsDbContext.State.Join(_smsDbContext.Country,
                ai => ai.CountryID,
                al => al.CountryID,
                (ai, al) => new StateViewModel
                {
                    StateID = ai.StateID,
                    StateName = ai.StateName,
                    StateShotName = ai.StateShotName,
                    Country = al.CountryName,
                    CountryID = al.CountryID,
                    CreatedBy = ai.CreatedBy,
                    CreateDate = ai.CreateDate,
                    UpdatedBy = ai.UpdatedBy,
                    UpdatedDate = ai.UpdatedDate,
                    IsActive = ai.IsActive,
                }).Where(x => x.StateID==id && x.IsActive).FirstOrDefaultAsync();
            state.Countries = await _smsDbContext.Country.Where(x=>x.IsActive).ToListAsync();
            return View(state);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateState(StateViewModel stateModel)
        {
            var state = await _smsDbContext.State.FirstOrDefaultAsync(x => x.StateID == stateModel.StateID);
            if (state != null)
            {
                state.CountryID= stateModel.CountryID;
                state.StateName= stateModel.StateName;
                state.StateShotName= stateModel.StateShotName;
                state.UpdatedDate = DateTime.Now;
                state.UpdatedBy = 1;
                state.IsActive = true;
                await _smsDbContext.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> DeleteState(int id)
        {
            var state = new StateViewModel();
            state = await _smsDbContext.State.Join(_smsDbContext.Country,
                ai => ai.CountryID,
                al => al.CountryID,
                (ai, al) => new StateViewModel
                {
                    StateID = ai.StateID,
                    StateName = ai.StateName,
                    StateShotName = ai.StateShotName,
                    Country = al.CountryName,
                    CountryID = al.CountryID,
                    CreatedBy = ai.CreatedBy,
                    CreateDate = ai.CreateDate,
                    UpdatedBy = ai.UpdatedBy,
                    UpdatedDate = ai.UpdatedDate,
                    IsActive = ai.IsActive,
                }).Where(x => x.StateID == id && x.IsActive).FirstOrDefaultAsync();
            state.Countries = await _smsDbContext.Country.ToListAsync();
            return View(state);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteState(StateViewModel stateModel)
        {
            var stateData = new StateMasterModel();

            var state = await _smsDbContext.State.FirstOrDefaultAsync(x => x.StateID == stateModel.StateID);
            if (state != null)
            {
                state.UpdatedBy = 1;
                state.IsActive = false;
                await _smsDbContext.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
