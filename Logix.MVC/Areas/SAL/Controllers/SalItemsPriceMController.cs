using Logix.Application.Interfaces.IServices;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.SAL.Controllers
{
    [Area("SAL")]
    public class SalItemsPriceMController : Controller
    {
        private readonly ISalServiceManager salServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly IDDListHelper listHelper;
        private readonly ISession _session;

        public SalItemsPriceMController(
           ISalServiceManager salServiceManager,
           IPermissionHelper permission,
           IWebHostEnvironment env,
           IDDListHelper listHelper,
           IHttpContextAccessor httpContextAccessor)
        {
            this.salServiceManager = salServiceManager;
            this.permission = permission;
            this.env = env;
            this.listHelper = listHelper;
            _session = httpContextAccessor.HttpContext.Session;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
