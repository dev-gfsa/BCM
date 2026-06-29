using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.HR.Controllers
{
    [Area("HR")]
    public class HrTrainingBagController : Controller
    {
        private readonly IFilesHelper filesHelper;

        public IFilesHelper FilesHelper => filesHelper;

        public HrTrainingBagController(IFilesHelper filesHelper)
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
        public IActionResult HrTrainingBagView()
        {
          
            return View();
        }
    }
}
