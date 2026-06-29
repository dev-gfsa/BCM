using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.HR.Controllers
{
    [Area("HR")]
    public class HrEmployeeController : Controller
    {
        private readonly IFilesHelper filesHelper;

        public HrEmployeeController(IFilesHelper filesHelper)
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
        public IActionResult Edit()
        {
            setErrors();
            return View();
        }  public IActionResult Delete()
        {
            return View();
           
        }
        //اضافة وظيفة اضافية
        public IActionResult Employee_Sub_Add()
        {
            setErrors();
            return View();
        }
    }
}
