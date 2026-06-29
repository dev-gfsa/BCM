using Logix.Application.Common;
using Logix.Application.Interfaces.IServices;
using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.SAL.Controllers
{
    [Area("SAL")]
    public class SalTransactionController : Controller
    {
        private readonly ISalServiceManager salServiceManager;
        private readonly IPermissionHelper permission;
        private readonly IWebHostEnvironment env;
        private readonly IDDListHelper listHelper;
        private readonly ISessionHelper session;

        public SalTransactionController(
           ISalServiceManager salServiceManager,
           IPermissionHelper permission,
           IWebHostEnvironment env,
           IDDListHelper listHelper,
           ISessionHelper session)
        {
            this.salServiceManager = salServiceManager;
            this.permission = permission;
            this.env = env;
            this.listHelper = listHelper;
            this.session = session;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
