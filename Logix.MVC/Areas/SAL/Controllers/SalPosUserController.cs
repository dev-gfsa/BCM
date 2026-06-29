using Logix.Application.DTOs.SAL;
using Logix.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.SAL.Controllers
{
    [Area("SAL")]
    public class SalPosUserController : Controller
    {
        private readonly ISalServiceManager salServiceManager;

        public SalPosUserController(ISalServiceManager salServiceManager)
        {
            this.salServiceManager = salServiceManager;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
