using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.HR.Controllers
{
    [Area("HR")]
    public class HRSettingController : Controller
    {
        private readonly IFilesHelper filesHelper;

        public HRSettingController(IFilesHelper filesHelper)
        {
            this.filesHelper = filesHelper;
        }
        [NonAction]
        private void setErrors()
        {
            var errors = new ErrorsHelper(ModelState);
            ViewData["ERRORS"] = errors;
        }

        public IActionResult Index()
        {
            setErrors();
                return View();
        }
    }
}
