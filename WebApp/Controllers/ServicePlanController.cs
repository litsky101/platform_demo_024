using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Controllers
{
    public class ServicePlanController : Controller
    {
        private readonly IServicePlanService _service;
        private readonly ILogger<ServicePlanController> _logger;
        public ServicePlanController(IServicePlanService service, ILogger<ServicePlanController> logger)
        {
            _service = service;
            _logger = logger;
        }
        public async Task<IActionResult> Index()
        {
            var servicePlans = await _service.GetAllAsync();

            return View(servicePlans);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult>Add(ServicePlanViewModel request)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _service.SaveAsync(request);

                    if(result)
                    {
                        TempData["Message"] = "Successfully save!";
                        TempData["Error"] = null;
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        TempData["Message"] = null;
                        TempData["Error"] = "Failed to save. Please try again";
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
