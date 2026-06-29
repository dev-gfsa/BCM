using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.OPM.Controllers
{
    [Area("OPM")]
    public class LaborContarctDetailsController : Controller
    {
        private readonly IPermissionHelper permission;

        public LaborContarctDetailsController(IPermissionHelper permission)
        {
            this.permission = permission;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<ActionResult> Add()
        {
            setErrors();
            var chk = await permission.HasPermission(65, PermissionType.Add);
            if (!chk)
            {
                return View("AccessDenied");
            }


            return View();
        }
        public IActionResult Edit()
        {
            return View();
        }

        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }
    }
}
