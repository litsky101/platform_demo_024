using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Controllers
{
    public class TimesheetController : Controller
    {
        private readonly ITimesheetService _service;
        private readonly IServicePlanService _servicePlanService;
        private readonly ILogger<TimesheetController> _logger;
        public TimesheetController(ITimesheetService service, IServicePlanService servicePlanService, ILogger<TimesheetController> logger)
        {
            _service = service;
            _servicePlanService = servicePlanService;
            _logger = logger;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Timesheets(int servicePlanId)
        {
            var timeSheet = await _service.GetById(servicePlanId);

            return PartialView("_Timesheet", timeSheet);
        }

        public async Task<IActionResult> Add()
        {
            var servicePlans = await _servicePlanService.GetAllAsync();

            var servicePlanIds = servicePlans.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Id.ToString()
            });

            var model = new TimesheetViewModel
            {
                ServicePlans = servicePlanIds
            };

            return View(model);
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Add(TimesheetViewModel request)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _service.SaveAsync(request);

                    if (result)
                    {
                        TempData["Message"] = "Successfully save new Timesheet!";
                        TempData["Error"] = null;
                        return RedirectToAction("Index", "ServicePlan");
                    }
                    else
                    {
                        TempData["Message"] = null;
                        TempData["Error"] = "Failed to save timesheet. Please try again";
                    }
                }

                return View(request);
            }
            catch
            {
                return RedirectToAction("Error", "Home");
            }
        }
    }
}
