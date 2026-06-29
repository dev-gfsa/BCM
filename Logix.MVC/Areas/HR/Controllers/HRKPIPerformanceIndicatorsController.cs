using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.HR.Controllers
{
    [Area("HR")]
    public class HRKPIPerformanceIndicatorsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Add()
        {
            return View();
        }
        public IActionResult Edit()
        {
            return View();
        }
        public IActionResult Deiete()
        {
            return View();
        }
    }
}
