using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.HR.Controllers
{
    [Area("HR")]
    public class HRKPITemplatesController : Controller
    {
       
        private readonly IFilesHelper filesHelper;

        public HRKPITemplatesController(IFilesHelper filesHelper)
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
            return View();
        }
        public IActionResult Add()
        {
            setErrors();
            return View();
        }
        [HttpGet]
        public IActionResult Edit()
        {
            setErrors();
            return View();
        }
        public IActionResult Delete()
        {
            return View();
        }
    }
}
