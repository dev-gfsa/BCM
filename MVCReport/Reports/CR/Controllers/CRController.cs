using Microsoft.AspNetCore.Mvc;

namespace MVCReport.Reports.CR.Controllers
{
	public class CRController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
