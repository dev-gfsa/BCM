using Logix.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.SAL.Controllers
{
    [Area("SAL")]
    public class SalPosSettingController : Controller
    {
        private readonly ISalServiceManager salServiceManager;

        public SalPosSettingController(ISalServiceManager salServiceManager)
        {
            this.salServiceManager = salServiceManager;
        }


        public IActionResult Index()
        {
            return View();
        }
    }
}
