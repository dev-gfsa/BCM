using Logix.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
namespace Logix.MVC.Areas.HR.Controllers
{
    [Area("HR")]
    public class HREvaluationAnnualIncreaseConfigController : Controller
    {
       
        private readonly IFilesHelper filesHelper;

        public IFilesHelper FilesHelper => filesHelper;

        public HREvaluationAnnualIncreaseConfigController(IFilesHelper filesHelper)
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
