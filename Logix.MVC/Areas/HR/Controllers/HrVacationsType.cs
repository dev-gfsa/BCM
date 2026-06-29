using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.HR.Controllers
{
    [Area("HR")]

    public class HrVacationsType : Controller
    {
      
            private readonly IFilesHelper filesHelper;

            public HrVacationsType(IFilesHelper filesHelper)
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
        }
        //سياسة الإجازة
        public IActionResult VacationPolicies()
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
