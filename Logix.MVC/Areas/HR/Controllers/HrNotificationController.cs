using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace Logix.MVC.Areas.HR.Controllers
{
    [Area("HR")]
    public class HrNotificationController : Controller
    {
        private readonly IFilesHelper filesHelper;

        public IFilesHelper FilesHelper => filesHelper;

        public HrNotificationController(IFilesHelper filesHelper)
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
            return View();
        }
        public IActionResult Edit()
        {
            return View();
        }
        public IActionResult Delete()
        {
            return View();
        }
        public IActionResult NotificationsType()
        {
            return View();
        } 
        public IActionResult NotificationsTypeAdd()
        {
            setErrors();
            return View();
        }
        public IActionResult NotificationsTypeEdit()
        {
            setErrors();
            return View();
        } 
        public IActionResult Occasions()
        {
           
            return View();
        }
        public IActionResult OccasionsAdd()
        {
            setErrors();
            return View();
        } 
        public IActionResult OccasionsEdit()
        {
            setErrors();
            return View();
        }
    }
}
