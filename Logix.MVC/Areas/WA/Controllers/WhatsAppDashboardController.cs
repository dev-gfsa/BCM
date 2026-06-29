using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.WA.Controllers
{
    [Area("WA")]
    public class WhatsAppDashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
